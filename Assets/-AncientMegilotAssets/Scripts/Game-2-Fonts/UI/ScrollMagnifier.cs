using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

// Magnifying lens over the scroll. Sits on Scroll-Container (the scroll Image's parent), so pointer events
// from the scroll and from anything layered on it (highlights) reach it.
// Mouse: shows on hover and follows the pointer. Touch: shows on press, follows the drag, stays where released.
// The lens is the glass's center at the pointer; inside, a copy of the scroll image scaled by Zoom.
public class ScrollMagnifier : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler,
    IPointerDownHandler, IBeginDragHandler, IDragHandler
{
    [Tooltip("The scroll image being magnified.")]
    [SerializeField] Image _scrollImage;
    [Tooltip("Lens root. Its pivot must be the glass's center. Children: mask (with the zoom image) and the ring on top.")]
    [SerializeField] RectTransform _lens;
    [Tooltip("Copy of the scroll inside the lens mask. Anchored at the lens pivot.")]
    [SerializeField] Image _zoomImage;
    [Tooltip("How much bigger the scroll looks inside the lens.")]
    [SerializeField, Range(1f, 5f)] float _zoom = 2f;

    void Awake()
    {
        Hide();
    }

    void OnDisable()
    {
        Hide();
    }

    public void OnPointerEnter(PointerEventData eventData) { MoveTo(eventData); }
    public void OnPointerMove(PointerEventData eventData) { MoveTo(eventData); }
    public void OnPointerDown(PointerEventData eventData) { MoveTo(eventData); }
    public void OnBeginDrag(PointerEventData eventData) { MoveTo(eventData); }
    public void OnDrag(PointerEventData eventData) { MoveTo(eventData); }

    public void OnPointerExit(PointerEventData eventData)
    {
        // A lifted finger also "exits": keep the lens where it was left.
        if (IsTouch(eventData)) return;
        Hide();
    }

    void MoveTo(PointerEventData eventData)
    {
        if (_scrollImage == null || _lens == null || _zoomImage == null || _scrollImage.sprite == null) { Hide(); return; }

        RectTransform scrollRect = _scrollImage.rectTransform;
        Camera cam = eventData.pressEventCamera != null ? eventData.pressEventCamera : eventData.enterEventCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(scrollRect, eventData.position, cam, out Vector2 local)) return;

        // Keep the lens center on the scroll while dragging past its edge.
        Rect r = scrollRect.rect;
        local.x = Mathf.Clamp(local.x, r.xMin, r.xMax);
        local.y = Mathf.Clamp(local.y, r.yMin, r.yMax);

        _lens.position = scrollRect.TransformPoint(local);

        // Same picture, scaled around the point under the lens center.
        RectTransform zoomRect = _zoomImage.rectTransform;
        _zoomImage.sprite = _scrollImage.sprite;
        _zoomImage.preserveAspect = _scrollImage.preserveAspect;
        zoomRect.pivot = scrollRect.pivot;
        zoomRect.sizeDelta = r.size * _zoom;
        zoomRect.anchoredPosition = -local * _zoom;

        if (!_lens.gameObject.activeSelf) _lens.gameObject.SetActive(true);
    }

    void Hide()
    {
        if (_lens != null && _lens.gameObject.activeSelf) _lens.gameObject.SetActive(false);
    }

    static bool IsTouch(PointerEventData eventData)
    {
        return eventData is ExtendedPointerEventData extended && extended.pointerType == UIPointerType.Touch;
    }
}
