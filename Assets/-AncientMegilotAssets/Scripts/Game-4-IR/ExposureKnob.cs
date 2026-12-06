using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class ExposureKnob : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    [SerializeField] private RectTransform knobVisual;
    [SerializeField] private RectTransform largeKnobVisual;
    [SerializeField] private RectTransform exposureIndicator;
    [SerializeField] private TextMeshProUGUI exposureLabel;

    [Header("Settings")]
    [SerializeField] private float minimumAngle = 135f;
    [SerializeField] private float maximumAngle = -135f;
    [SerializeField, Min(1f)] private float dragDistance = 200f;
    [SerializeField, Range(0f, 1f)] private float value = 0f;

    //properties
    public float Value => value;
    public bool IsDragging { get; private set; }
    public bool AllowMouseInput { get; set; } = true;

    //private variables
    private RectTransform _dragArea;
    private Quaternion _initialRotation;
    private Quaternion _largeInitialRotation;
    private float _startMouseY;
    private float _startValue;

    private void Awake()
    {
        _dragArea = (RectTransform)transform;
        _initialRotation = knobVisual.localRotation;

        if (largeKnobVisual != null)
            _largeInitialRotation = largeKnobVisual.localRotation;
        SetValue(0f);
    }

    public void SetValue(float newValue)
    {
        value = Mathf.Clamp01(newValue);

        float angle = Mathf.Lerp(minimumAngle, maximumAngle, value);
        knobVisual.localRotation = _initialRotation * Quaternion.Euler(0f, 0f, angle);
        Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
        knobVisual.localRotation = _initialRotation * rotation;

        if (largeKnobVisual != null)
            largeKnobVisual.localRotation = _largeInitialRotation * rotation;

        UpdateExposureIndicator();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!AllowMouseInput)
            return;

        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (!TryGetLocalPosition(eventData, out Vector2 position))
            return;

        IsDragging = true;
        _startMouseY = position.y;
        _startValue = value;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!AllowMouseInput || !IsDragging)
            return;

        if (!TryGetLocalPosition(eventData, out Vector2 position))
            return;

        float change = (position.y - _startMouseY) / dragDistance;
        SetValue(_startValue + change);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        IsDragging = false;
    }

    private void OnDisable()
    {
        IsDragging = false;
    }

    private bool TryGetLocalPosition(PointerEventData eventData, out Vector2 position)
    {
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(_dragArea, eventData.position, eventData.pressEventCamera, out position);
    }

    private void UpdateExposureIndicator()
    {
        if (exposureIndicator == null || exposureLabel == null)
            return;

        float targetY;
        string label;

        if (value < 1f / 3f)
        {
            targetY = 43f;
            label = "HIGH";
        }
        else if (value < 2f / 3f)
        {
            targetY = 0f;
            label = "MID";
        }
        else
        {
            targetY = -43f;
            label = "LOW";
        }

        Vector2 position = exposureIndicator.anchoredPosition;
        position.y = targetY;
        exposureIndicator.anchoredPosition = position;
        exposureLabel.text = label;
    }
}