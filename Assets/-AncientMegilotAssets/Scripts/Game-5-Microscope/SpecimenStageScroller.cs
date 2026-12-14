using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Microscope zoom: the mouse wheel over this image steps through the stages
// (scroll up = zoom in, scroll down = zoom out). Each stage brings its own image and label.
// Starts at the first stage each time it is shown. Needs Raycast Target on the Image so it receives the wheel.
public class SpecimenStageScroller : MonoBehaviour, IScrollHandler
{
    [SerializeField] Image _image;
    [Tooltip("Default stages, from the whole scroll (first) to the closest zoom (last). Used until SetStages gives an animal's own.")]
    [SerializeField] List<SpecimenStage> _stages = new List<SpecimenStage>();
    [Tooltip("Seconds between two steps, so a touchpad's many small scroll events don't skip stages.")]
    [SerializeField] float _stepDelay = 0.08f;
    [Tooltip("Flip if scrolling up should zoom out instead.")]
    [SerializeField] bool _invert;

    [Header("Label (optional)")]
    [Tooltip("The label box. Hidden on stages without a message.")]
    [SerializeField] RectTransform _caption;
    [SerializeField] TextMeshProUGUI _captionText;
    [Tooltip("Distance of the label from the image's right edge.")]
    [SerializeField] float _captionRightMargin = 23f;
    [Tooltip("Distance from the bottom edge, for stages with the label at the bottom.")]
    [SerializeField] float _captionBottomMargin = 23f;
    [Tooltip("Distance from the top edge, for stages with the label at the top.")]
    [SerializeField] float _captionTopMargin = 25f;

    int _stage;
    float _nextStepTime;
    List<SpecimenStage> _active;

    public int Stage => _stage;
    List<SpecimenStage> Active => _active != null && _active.Count > 0 ? _active : _stages;

    void OnEnable()
    {
        SetStage(0);
    }

    // Use these stages instead of the default ones (null or empty = back to the defaults). Starts at the first stage.
    public void SetStages(List<SpecimenStage> stages)
    {
        _active = stages;
        SetStage(0);
    }

    public void OnScroll(PointerEventData eventData)
    {
        float delta = eventData.scrollDelta.y;
        if (Mathf.Approximately(delta, 0f) || Time.unscaledTime < _nextStepTime) return;

        int step = delta > 0f ? 1 : -1;
        if (_invert) step = -step;
        SetStage(_stage + step);
        _nextStepTime = Time.unscaledTime + _stepDelay;
    }

    public void SetStage(int stage)
    {
        List<SpecimenStage> stages = Active;
        if (stages.Count == 0) return;
        _stage = Mathf.Clamp(stage, 0, stages.Count - 1);
        SpecimenStage current = stages[_stage];
        if (_image != null && current != null) _image.sprite = current.image;
        ShowCaption(current);
    }

    void ShowCaption(SpecimenStage stage)
    {
        if (_caption == null) return;
        bool show = stage != null && !string.IsNullOrEmpty(stage.message);
        _caption.gameObject.SetActive(show);
        if (!show) return;

        if (_captionText != null) _captionText.text = AnimalOption.ForRtl(_captionText, stage.message);
        float y = stage.messageAtTop ? 1f : 0f;
        _caption.anchorMin = _caption.anchorMax = new Vector2(1f, y);
        _caption.pivot = new Vector2(1f, y);
        _caption.anchoredPosition = new Vector2(-_captionRightMargin, stage.messageAtTop ? -_captionTopMargin : _captionBottomMargin);
    }
}
