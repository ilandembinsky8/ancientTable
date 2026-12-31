using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InfraRedGameManager : MonoBehaviour
{
    private enum ScanState
    {
        Selecting,
        Wavelength,
        Exposure,
        Won,
        FinalReveal
    }

    [Header("Scroll Data")]
    [SerializeField] private ScrollScanData[] scrolls;

    [Header("References")]
    [SerializeField] private ScanInputController scanInput;
    [SerializeField] private Image scrollImage;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private GameObject[] stageCheckmarks;
    [SerializeField] private Image stageOverlay;
    [SerializeField] private GameObject exposurePopup;

    [Header("Screen State")]
    [SerializeField] private GameObject selectionPrompt;
    [SerializeField] private GameObject scanControls;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject scanCheckmarksRow;
    [SerializeField] private GameObject exposureInstruction;
    [SerializeField] private GameObject scanActionLabel;
    [SerializeField] private GameObject scanActionButton;
    [SerializeField] private GameObject resultQuotePanel;
    [SerializeField] private Button[] scrollSelectionButtons;

    [Header("Scan and Results Content")]
    [SerializeField] private Image blackAndWhitePreview;
    [SerializeField] private TMP_Text resultsBody;
    [SerializeField] private TMP_Text quoteHeading;
    [SerializeField] private TMP_Text quoteBody;

    [Header("Scanning")]
    [SerializeField, Min(0.1f)] private float confirmationDuration = 0.5f;

    [Header("Events")]
    [SerializeField] private UnityEvent onScrollCompleted = new UnityEvent();

    //private variables
    private ScrollScanData _currentScroll;
    private int _currentStageIndex;
    private float _timeInsideTarget;
    private ScanState _state = ScanState.Selecting;
    private bool _exposureReady;
    private float _exposureStart;

    private void Update()
    {
        switch (_state)
        {
            case ScanState.Wavelength:
                UpdateWavelengthStage();
                break;

            case ScanState.Exposure:
                UpdateExposureStage();
                break;
        }
    }

    public ScrollScanData GetScrollData(int index)
    {
        if (scrolls == null || index < 0 || index >= scrolls.Length)
            return null;

        return scrolls[index];
    }

    public void RestartGame()
    {
        _state = ScanState.Selecting;
        _currentScroll = null;
        _currentStageIndex = 0;
        _timeInsideTarget = 0f;
        _exposureReady = false;

        ClearCheckmarks();
        LoadScrollContent(null);

        selectionPrompt.SetActive(true);
        scanControls.SetActive(false);
        winPanel.SetActive(false);
        SetResultContentVisible(false);
        exposurePopup.SetActive(false);
        stageOverlay.enabled = false;
        SetOverlayAlpha(0f);

        SetScrollSelectionEnabled(true);
        instructionText.text = "בחרו מגילה לסריקה";
    }

    public void SelectScroll(int index)
    {
        if (_state != ScanState.Selecting)
            return;

        ScrollScanData selectedScroll = GetScrollData(index);

        if (!IsValidScroll(selectedScroll))
        {
            Debug.LogError($"Scroll data or checkmark setup is invalid for index {index}.", this);
            return;
        }

        _currentScroll = selectedScroll;
        _currentStageIndex = 0;
        _timeInsideTarget = 0f;
        _exposureReady = false;
        _state = ScanState.Wavelength;

        ClearCheckmarks();
        LoadScrollContent(_currentScroll);

        selectionPrompt.SetActive(false);
        scanControls.SetActive(true);
        winPanel.SetActive(false);

        SetScrollSelectionEnabled(false);
        ShowCurrentInstruction();
    }

    private void LoadScrollContent(ScrollScanData data)
    {
        scrollImage.sprite = data != null ? data.initialImage : null;
        scrollImage.enabled = scrollImage.sprite != null;
        scrollImage.preserveAspect = true;

        if (blackAndWhitePreview != null)
        {
            blackAndWhitePreview.sprite = data != null ? data.blackAndWhiteImage : null;
            blackAndWhitePreview.enabled = blackAndWhitePreview.sprite != null;
            blackAndWhitePreview.preserveAspect = true;
        }

        if (quoteHeading != null)
            quoteHeading.text = data != null ? data.quoteTitle : "";

        if (quoteBody != null)
            quoteBody.text = data != null ? data.quoteText : "";
    }

    private void UpdateWavelengthStage()
    {
        ScanStage stage = _currentScroll.stages[_currentStageIndex];

        if (HasHeldTarget(stage.Matches(scanInput.Wavelength)))
            BeginExposureStage();
    }


    private void BeginExposureStage()
    {
        _state = ScanState.Exposure;
        _timeInsideTarget = 0f;
        _exposureStart = scanInput.Exposure;

        stageOverlay.sprite = _currentScroll.stageImages[_currentStageIndex];
        SetOverlayAlpha(0f);
        stageOverlay.enabled = true;

        exposurePopup.SetActive(true);
    }

    private bool HasHeldTarget(bool insideTarget)
    {
        if (!insideTarget)
        {
            _timeInsideTarget = 0f;
            return false;
        }

        _timeInsideTarget += Time.deltaTime;
        return _timeInsideTarget >= confirmationDuration;
    }

    private void CompleteCurrentStage()
    {
        scrollImage.sprite = stageOverlay.sprite;
        stageOverlay.enabled = false;
        exposurePopup.SetActive(false);

        stageCheckmarks[_currentStageIndex].SetActive(true);
        _currentStageIndex++;
        _timeInsideTarget = 0f;

        if (_currentStageIndex == _currentScroll.stages.Length)
        {
            _state = ScanState.FinalReveal;
            StartCoroutine(RevealFinalImage());
            return;
        }

        _state = ScanState.Wavelength;
        ShowCurrentInstruction();
    }

    private void CompleteScroll()
    {
        _state = ScanState.Won;
        _timeInsideTarget = 0f;

        scrollImage.sprite = _currentScroll.readableImage;
        TMP_Text resultLabel = resultsBody != null ? resultsBody : instructionText;
        resultLabel.text = string.IsNullOrWhiteSpace(_currentScroll.resultsText) ? "הסריקה הושלמה!" : _currentScroll.resultsText;
        SetResultContentVisible(true);
        winPanel.SetActive(true);

        onScrollCompleted.Invoke();
    }

    private void SetResultContentVisible(bool showingResults)
    {
        if (scanCheckmarksRow != null)
            scanCheckmarksRow.SetActive(!showingResults);
        if (exposureInstruction != null)
            exposureInstruction.SetActive(!showingResults);
        if (scanActionLabel != null)
            scanActionLabel.SetActive(!showingResults);
        if (scanActionButton != null)
            scanActionButton.SetActive(!showingResults);
        if (resultQuotePanel != null)
            resultQuotePanel.SetActive(showingResults &&
                (!string.IsNullOrWhiteSpace(_currentScroll.quoteTitle) ||
                 !string.IsNullOrWhiteSpace(_currentScroll.quoteText)));
    }

    private IEnumerator RevealFinalImage()
    {
        const float duration = 0.25f;

        stageOverlay.sprite = _currentScroll.readableImage;
        SetOverlayAlpha(0f);
        stageOverlay.enabled = true;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            yield return null;
            elapsed += Time.deltaTime;
            SetOverlayAlpha(Mathf.Clamp01(elapsed / duration));
        }

        stageOverlay.enabled = false;
        CompleteScroll();
    }

    private void ShowCurrentInstruction()
    {
        if (_state == ScanState.Exposure)
        {
            instructionText.text = "כוונו את החשיפה כדי לחשוף את הכתב";
            return;
        }

        ScanStage stage = _currentScroll.stages[_currentStageIndex];
        instructionText.text = $"כוונו את אורך הגל: {stage.stageName}";
    }

    private void SetScrollSelectionEnabled(bool interactable)
    {
        foreach (Button button in scrollSelectionButtons)
        {
            if (button != null)
                button.interactable = interactable;
        }
    }

    private void ClearCheckmarks()
    {
        if (stageCheckmarks == null)
            return;

        foreach (GameObject checkmark in stageCheckmarks)
        {
            if (checkmark != null)
                checkmark.SetActive(false);
        }
    }

    private bool IsValidScroll(ScrollScanData data)
    {
        if (data == null || data.initialImage == null || data.readableImage == null ||
            data.stages == null || data.stages.Length != 4 ||
            stageCheckmarks == null || stageCheckmarks.Length != 4)
        {
            return false;
        }

        for (int i = 0; i < data.stages.Length; i++)
        {
            ScanStage stage = data.stages[i];

            if (stage == null || stageCheckmarks[i] == null ||
                stage.wavelengthMin > stage.wavelengthMax)
            {
                return false;
            }
        }
        return true;
    }

    private void UpdateExposureStage()
    {
        ScanStage stage = _currentScroll.stages[_currentStageIndex];

        if (!stage.Matches(scanInput.Wavelength))
        {
            _state = ScanState.Wavelength;
            _timeInsideTarget = 0f;

            SetOverlayAlpha(0f);
            stageOverlay.enabled = false;
            exposurePopup.SetActive(false);

            ShowCurrentInstruction();
            return;
        }

        float exposure = scanInput.Exposure;
        ExposureBand target = stage.requiredExposure;
        bool inTarget = ExposureBands.FromValue(exposure) == target;

        SetOverlayAlpha(inTarget ? 1f : GetExposureBlend(exposure, target));

        if (HasHeldTarget(inTarget))
            CompleteCurrentStage();
    }

    private float GetExposureBlend(float exposure, ExposureBand target)
    {
        ExposureBand startBand = ExposureBands.FromValue(_exposureStart);

        if (startBand == target)
            return 0f;

        float targetEdge;
        if ((int)startBand < (int)target)
            targetEdge = target == ExposureBand.Mid ? 1f / 3f : 2f / 3f;
        else
            targetEdge = target == ExposureBand.Mid ? 2f / 3f : 1f / 3f;

        return Mathf.InverseLerp(_exposureStart, targetEdge, exposure);
    }

    private void SetOverlayAlpha(float alpha)
    {
        Color color = stageOverlay.color;
        color.a = alpha;
        stageOverlay.color = color;
    }

    private void OnDisable()
    {
        _timeInsideTarget = 0f;
    }
}
