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
        Won
    }

    [Header("Scroll Data")]
    [SerializeField] private ScrollScanData[] scrolls;

    [Header("References")]
    [SerializeField] private ScanInputController scanInput;
    [SerializeField] private Image scrollImage;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private GameObject[] stageCheckmarks;

    [Header("Screen State")]
    [SerializeField] private GameObject selectionPrompt;
    [SerializeField] private GameObject scanControls;
    [SerializeField] private GameObject winPanel;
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

    private ScrollScanData _currentScroll;
    private int _currentStageIndex;
    private float _timeInsideTarget;
    private ScanState _state = ScanState.Selecting;
    private bool _exposureReady;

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

        if (resultsBody != null)
            resultsBody.text = data != null ? data.resultsText : "";

        if (quoteHeading != null)
            quoteHeading.text = data != null ? data.quoteTitle : "";

        if (quoteBody != null)
            quoteBody.text = data != null ? data.quoteText : "";
    }


    private void UpdateWavelengthStage()
    {
        ScanStage stage = _currentScroll.stages[_currentStageIndex];

        if (HasHeldTarget(stage.Matches(scanInput.Wavelength)))
            CompleteCurrentStage();
    }

    private void UpdateExposureStage()
    {
        float exposure = scanInput.Exposure;
        bool insideTarget = exposure >= _currentScroll.exposureMin && exposure <= _currentScroll.exposureMax;

        if (!_exposureReady)
        {
            if (!insideTarget)
                _exposureReady = true;

            return;
        }

        if (HasHeldTarget(insideTarget))
            CompleteScroll();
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
        stageCheckmarks[_currentStageIndex].SetActive(true);
        _currentStageIndex++;
        _timeInsideTarget = 0f;

        if (_currentStageIndex >= _currentScroll.stages.Length)
        {
            _state = ScanState.Exposure;
            _exposureReady = false;
        }

        ShowCurrentInstruction();
    }

    private void CompleteScroll()
    {
        _state = ScanState.Won;
        _timeInsideTarget = 0f;

        scrollImage.sprite = _currentScroll.readableImage;
        instructionText.text = "הסריקה הושלמה!";

        scanControls.SetActive(false);
        winPanel.SetActive(true);

        onScrollCompleted.Invoke();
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

        return data.exposureMin <= data.exposureMax;
    }

    private void OnDisable()
    {
        _timeInsideTarget = 0f;
    }
}