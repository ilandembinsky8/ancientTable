using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Picker wheel for a vertical ScrollRect (put it on the same object as the ScrollRect):
// - a fixed Center Mark sits still while the items scroll past it
// - the item nearest the mark is full size, items further away get smaller
// - the item over the mark gets OnCenterMarkEnter / OnCenterMarkExit (ICenterMarkHandler) while scrolling
// - every item gets its distance from the mark each frame (ICenterDistanceHandler), to size its own content
// - on release (or when the wheel stops) the nearest item snaps into the mark and gets Unity's
//   Select event (ISelectHandler); the previous one gets Deselect
// - Loop: the list wraps around endlessly (the rows are copied if one set can't fill the viewport)
public class ScrollCenterScaler : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IScrollHandler
{
    static readonly ExecuteEvents.EventFunction<ICenterMarkHandler> s_markEnter = (h, _) => h.OnCenterMarkEnter();
    static readonly ExecuteEvents.EventFunction<ICenterMarkHandler> s_markExit = (h, _) => h.OnCenterMarkExit();
    static readonly ExecuteEvents.EventFunction<ICenterDistanceHandler> s_distance =
        (h, d) => h.OnCenterDistance(((CenterDistanceEventData)d).Distance);

    [SerializeField] ScrollRect _scrollRect;
    [Tooltip("Optional. Padded so the first and last items can scroll to the mark.")]
    [SerializeField] VerticalLayoutGroup _contentLayout;
    [Tooltip("Fixed mark the items snap into. Empty = the middle of the viewport.")]
    [SerializeField] RectTransform _centerMark;

    [Header("Size")]
    [Tooltip("Scale of the item on the mark. Above 1 it grows past the others. In Loop mode the neighbors make room for it, and for a center mark taller than a row.")]
    [SerializeField, Range(1f, 2f)] float _centerScale = 1f;
    [Tooltip("Scale of an item at the edge of the falloff distance.")]
    [SerializeField, Range(0.1f, 1f)] float _edgeScale = 0.75f;
    [Tooltip("Distance from the mark, in viewport heights, where the edge scale is reached.")]
    [SerializeField, Range(0.05f, 1f)] float _falloff = 0.5f;
    [Tooltip("How the size drops from the mark (0) to the edge (1).")]
    [SerializeField] AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Snap & Select")]
    [Tooltip("Open the list scrolled to its middle item.")]
    [SerializeField] bool _startCentered = true;
    [Tooltip("Optional. The row sitting in the mark when the list opens and after Reset To Start. Overrides Start Centered.")]
    [SerializeField] RectTransform _startItem;
    [SerializeField] bool _snapToCenter = true;
    [Tooltip("How fast the list slides into place.")]
    [SerializeField] float _snapSpeed = 12f;
    [Tooltip("For the mouse wheel: snapping starts once the scroll speed drops below this.")]
    [SerializeField] float _snapVelocity = 60f;
    [Tooltip("For the mouse wheel: wait this long after the last wheel tick before snapping.")]
    [SerializeField] float _snapDelay = 0.15f;

    [Header("Loop")]
    [Tooltip("Scroll endlessly: the rows wrap around instead of stopping at the ends.")]
    [SerializeField] bool _loop;

    readonly Vector3[] _corners = new Vector3[4];
    int _paddedChildCount = -1;
    bool _centeredOnce;
    bool _hasStartPosition;
    bool _startItemPlaced;
    Vector2 _startPosition;
    bool _dragging;
    bool _userMoved;
    float _lastInputTime;
    RectTransform _selected;
    RectTransform _overMark;
    CenterDistanceEventData _distanceData;

    // Loop state: each row's place in the first layout, and the length of the whole wrapped list.
    RectTransform[] _loopItems;
    float[] _loopBaseY;
    float _loopLength;
    float _loopStride;
    float _loopItemHeight;

    public void OnBeginDrag(PointerEventData eventData) { _dragging = true; MarkInput(); }

    // Released: stop the fling and snap the nearest item into the mark right away.
    public void OnEndDrag(PointerEventData eventData)
    {
        _dragging = false;
        _userMoved = true;
        _scrollRect.velocity = Vector2.zero;
        _lastInputTime = float.NegativeInfinity;
    }

    public void OnScroll(PointerEventData eventData) { MarkInput(); }

    void MarkInput()
    {
        _userMoved = true;
        _lastInputTime = Time.unscaledTime;
    }

    void LateUpdate()
    {
        RectTransform content = _scrollRect.content;
        RectTransform viewport = _scrollRect.viewport;

        if (!_hasStartPosition)
        {
            _startPosition = content.anchoredPosition;
            _hasStartPosition = true;
        }

        if (_loop)
        {
            if (_loopItems == null && !InitLoop(content, viewport)) return;
        }
        // Items may be spawned at runtime, so re-pad whenever the item count changes.
        else if (_contentLayout != null && content.childCount != _paddedChildCount)
        {
            PadEnds(content, viewport);
            _paddedChildCount = content.childCount;
        }

        if (!_loop && _startCentered && !_centeredOnce && content.childCount > 0)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            _scrollRect.verticalNormalizedPosition = 0.5f;
            _centeredOnce = true;
        }

        if (_startItem != null && !_startItemPlaced)
        {
            if (!_loop) LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            PlaceInMark(_startItem, content);
            _startItemPlaced = true;
        }

        viewport.GetWorldCorners(_corners);
        float height = _corners[1].y - _corners[0].y;
        if (height <= 0f) return;
        float markY = MarkWorldY();
        if (_loop) WrapItems(content, markY);

        RectTransform nearest = null;
        float nearestOffset = float.MaxValue;
        if (_distanceData == null) _distanceData = new CenterDistanceEventData(EventSystem.current);

        foreach (RectTransform item in content)
        {
            if (!item.gameObject.activeSelf) continue;

            float offset = markY - item.TransformPoint(item.rect.center).y;
            float t = _curve.Evaluate(Mathf.Clamp01(Mathf.Abs(offset) / (height * _falloff)));
            item.localScale = Vector3.one * Mathf.Lerp(_centerScale, _edgeScale, t);
            _distanceData.Distance = Mathf.Abs(offset) / height;
            ExecuteEvents.Execute(item.gameObject, _distanceData, s_distance);

            if (Mathf.Abs(offset) < Mathf.Abs(nearestOffset))
            {
                nearest = item;
                nearestOffset = offset;
            }
        }

        if (nearest != _overMark) SetOverMark(nearest);

        if (_snapToCenter && nearest != null && CanSnap())
            SnapTowards(nearest, nearestOffset, content, viewport);
    }

    float MarkWorldY()
    {
        if (_centerMark != null) return _centerMark.TransformPoint(_centerMark.rect.center).y;
        return (_corners[0].y + _corners[1].y) * 0.5f;
    }

    bool CanSnap()
    {
        return !_dragging
            && Time.unscaledTime - _lastInputTime >= _snapDelay
            && Mathf.Abs(_scrollRect.velocity.y) < _snapVelocity;
    }

    void SnapTowards(RectTransform nearest, float worldOffset, RectTransform content, RectTransform viewport)
    {
        float localOffset = viewport.InverseTransformVector(new Vector3(0f, worldOffset, 0f)).y;

        if (Mathf.Abs(localOffset) > 0.5f)
        {
            _scrollRect.velocity = Vector2.zero;
            float step = localOffset * Mathf.Min(1f, _snapSpeed * Time.unscaledDeltaTime);
            content.anchoredPosition += new Vector2(0f, step);
            return;
        }

        // Settled. Only select after the player has scrolled, so nothing is picked on open.
        if (_userMoved && nearest != _selected) SelectItem(nearest);
    }

    void SetOverMark(RectTransform item)
    {
        BaseEventData data = new BaseEventData(EventSystem.current);
        if (_overMark != null) ExecuteEvents.Execute(_overMark.gameObject, data, s_markExit);
        _overMark = item;
        if (_overMark != null) ExecuteEvents.Execute(_overMark.gameObject, data, s_markEnter);
    }

    void SelectItem(RectTransform item)
    {
        BaseEventData data = new BaseEventData(EventSystem.current);
        if (_selected != null) ExecuteEvents.Execute(_selected.gameObject, data, ExecuteEvents.deselectHandler);
        _selected = item;
        ExecuteEvents.Execute(item.gameObject, data, ExecuteEvents.selectHandler);
    }

    // Forgets the chosen item, so the next scroll by the player chooses again (even the same item).
    public void ClearSelection()
    {
        if (_selected != null)
            ExecuteEvents.Execute(_selected.gameObject, new BaseEventData(EventSystem.current), ExecuteEvents.deselectHandler);
        _selected = null;
        _userMoved = false;
    }

    // Puts the list back where it opened (or Start Item in the mark) and forgets the chosen item.
    public void ResetToStart()
    {
        ClearSelection();
        _scrollRect.StopMovement();
        _dragging = false;
        if (_hasStartPosition) _scrollRect.content.anchoredPosition = _startPosition;
        _centeredOnce = false; // without Loop, Start Centered places it again
        _startItemPlaced = false; // Start Item, if set, is placed in the mark on the next frame
    }

    // Moves the list so the item's center sits on the mark.
    void PlaceInMark(RectTransform item, RectTransform content)
    {
        float markLocal = content.InverseTransformPoint(new Vector3(0f, MarkWorldY(), 0f)).y;
        int loopIndex = _loopItems != null ? System.Array.IndexOf(_loopItems, item) : -1;
        float itemY = (loopIndex >= 0 ? _loopBaseY[loopIndex] : item.localPosition.y) + item.rect.center.y;
        content.position += content.TransformVector(new Vector3(0f, markLocal - itemY, 0f));
        _scrollRect.velocity = Vector2.zero;
    }

    // Freezes the first layout and takes over row placement, copying the rows until they
    // are taller than the viewport plus a row on each end, so the seam is never in view.
    bool InitLoop(RectTransform content, RectTransform viewport)
    {
        if (content.childCount == 0) return false;

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);
        int setCount = content.childCount;
        float stride = setCount > 1
            ? Mathf.Abs(content.GetChild(0).localPosition.y - content.GetChild(1).localPosition.y)
            : ((RectTransform)content.GetChild(0)).rect.height;
        if (stride <= 0f) return false;

        int copies = Mathf.Max(0, Mathf.CeilToInt((viewport.rect.height + stride * 2f) / (setCount * stride)) - 1);
        for (int c = 0; c < copies; c++)
            for (int i = 0; i < setCount; i++)
                Instantiate(content.GetChild(i).gameObject, content);
        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        int count = content.childCount;
        _loopItems = new RectTransform[count];
        _loopBaseY = new float[count];
        for (int i = 0; i < count; i++)
        {
            _loopItems[i] = (RectTransform)content.GetChild(i);
            _loopBaseY[i] = _loopItems[i].localPosition.y;
        }
        _loopLength = count * stride;
        _loopStride = stride;
        _loopItemHeight = _loopItems[0].rect.height;

        // From here this script places the rows; the ends no longer stop the scroll.
        if (_contentLayout != null) _contentLayout.enabled = false;
        _scrollRect.movementType = ScrollRect.MovementType.Unrestricted;
        return true;
    }

    // Puts every row within half a list length of the mark, so the list has no ends.
    // Rows near the mark are pushed apart to make room for the bigger center row, or for a
    // center mark taller than a row, so the neighbors keep their gap to it.
    void WrapItems(RectTransform content, float markWorldY)
    {
        float markLocal = content.InverseTransformPoint(new Vector3(0f, markWorldY, 0f)).y;
        float half = _loopLength * 0.5f;
        float room = (_centerScale - 1f) * _loopItemHeight * 0.5f;
        if (_centerMark != null) room = Mathf.Max(room, (_centerMark.rect.height - _loopItemHeight) * 0.5f);
        for (int i = 0; i < _loopItems.Length; i++)
        {
            float d = Mathf.Repeat(_loopBaseY[i] - markLocal + half, _loopLength) - half;
            d += Mathf.Sign(d) * room * Mathf.Clamp01(Mathf.Abs(d) / _loopStride);
            Vector3 p = _loopItems[i].localPosition;
            p.y = markLocal + d;
            _loopItems[i].localPosition = p;
        }
    }

    // Pads the content so the first and last items can reach the mark.
    void PadEnds(RectTransform content, RectTransform viewport)
    {
        if (content.childCount == 0) return;

        Canvas.ForceUpdateCanvases();
        float itemHeight = ((RectTransform)content.GetChild(0)).rect.height;
        Rect view = viewport.rect;
        float markY = _centerMark != null
            ? viewport.InverseTransformPoint(_centerMark.TransformPoint(_centerMark.rect.center)).y
            : view.center.y;
        _contentLayout.padding.top = Mathf.Max(0, Mathf.RoundToInt(view.yMax - markY - itemHeight * 0.5f));
        _contentLayout.padding.bottom = Mathf.Max(0, Mathf.RoundToInt(markY - view.yMin - itemHeight * 0.5f));
        LayoutRebuilder.MarkLayoutForRebuild(content);
    }
}
