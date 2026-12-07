using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Picker wheel for a vertical ScrollRect (put it on the same object as the ScrollRect):
// - a fixed Center Mark sits still while the items scroll past it
// - the item nearest the mark is full size, items further away get smaller
// - the item over the mark gets OnCenterMarkEnter / OnCenterMarkExit (ICenterMarkHandler) while scrolling
// - on release (or when the wheel stops) the nearest item snaps into the mark and gets Unity's
//   Select event (ISelectHandler); the previous one gets Deselect
public class ScrollCenterScaler : MonoBehaviour, IBeginDragHandler, IEndDragHandler, IScrollHandler
{
    static readonly ExecuteEvents.EventFunction<ICenterMarkHandler> s_markEnter = (h, _) => h.OnCenterMarkEnter();
    static readonly ExecuteEvents.EventFunction<ICenterMarkHandler> s_markExit = (h, _) => h.OnCenterMarkExit();

    [SerializeField] ScrollRect _scrollRect;
    [Tooltip("Optional. Padded so the first and last items can scroll to the mark.")]
    [SerializeField] VerticalLayoutGroup _contentLayout;
    [Tooltip("Fixed mark the items snap into. Empty = the middle of the viewport.")]
    [SerializeField] RectTransform _centerMark;

    [Header("Size")]
    [Tooltip("Scale of an item at the edge of the falloff distance.")]
    [SerializeField, Range(0.1f, 1f)] float _edgeScale = 0.75f;
    [Tooltip("Distance from the mark, in viewport heights, where the edge scale is reached.")]
    [SerializeField, Range(0.1f, 1f)] float _falloff = 0.5f;
    [Tooltip("How the size drops from the mark (0) to the edge (1).")]
    [SerializeField] AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Snap & Select")]
    [Tooltip("Open the list scrolled to its middle item.")]
    [SerializeField] bool _startCentered = true;
    [SerializeField] bool _snapToCenter = true;
    [Tooltip("How fast the list slides into place.")]
    [SerializeField] float _snapSpeed = 12f;
    [Tooltip("For the mouse wheel: snapping starts once the scroll speed drops below this.")]
    [SerializeField] float _snapVelocity = 60f;
    [Tooltip("For the mouse wheel: wait this long after the last wheel tick before snapping.")]
    [SerializeField] float _snapDelay = 0.15f;

    readonly Vector3[] _corners = new Vector3[4];
    int _paddedChildCount = -1;
    bool _centeredOnce;
    bool _dragging;
    bool _userMoved;
    float _lastInputTime;
    RectTransform _selected;
    RectTransform _overMark;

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

        // Items may be spawned at runtime, so re-pad whenever the item count changes.
        if (_contentLayout != null && content.childCount != _paddedChildCount)
        {
            PadEnds(content, viewport);
            _paddedChildCount = content.childCount;
        }

        if (_startCentered && !_centeredOnce && content.childCount > 0)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            _scrollRect.verticalNormalizedPosition = 0.5f;
            _centeredOnce = true;
        }

        viewport.GetWorldCorners(_corners);
        float height = _corners[1].y - _corners[0].y;
        if (height <= 0f) return;
        float markY = MarkWorldY();

        RectTransform nearest = null;
        float nearestOffset = float.MaxValue;

        foreach (RectTransform item in content)
        {
            if (!item.gameObject.activeSelf) continue;

            float offset = markY - item.TransformPoint(item.rect.center).y;
            float t = _curve.Evaluate(Mathf.Clamp01(Mathf.Abs(offset) / (height * _falloff)));
            item.localScale = Vector3.one * Mathf.Lerp(1f, _edgeScale, t);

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
