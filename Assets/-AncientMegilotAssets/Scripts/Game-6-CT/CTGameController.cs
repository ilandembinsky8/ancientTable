using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CTGameController : MonoBehaviour
{
    [Header("Specimen selection")]
    [SerializeField] private CTSpecimen[] specimens;
    [SerializeField] private Image specimenImage;

    [Header("Scan Sequence")]
    [SerializeField] private Sprite[] scanFrames;

    [Header("Scanner")]
    [SerializeField] private CTScanner scanner;
    [SerializeField] private RectTransform scanTrack;
    [SerializeField] private RectTransform scanStrip;
    [SerializeField] private RectTransform[] regionRects;
    [SerializeField][Min(0.01f)] private float scanSeconds = 2f;
    [SerializeField][Min(0.01f)] private float decaySeconds = 2f;
    [SerializeField] private Image scanPreview;
    [SerializeField] private Slider progressSlider;
    [SerializeField] private TMP_Text progressLabel;

    [Header("UI Panels")]
    [SerializeField] private GameObject smallPanel;
    [SerializeField] private GameObject sequencelPanel;
    [SerializeField] private GameObject scanControlsPanel;
    [SerializeField] private GameObject startContainerPanel;
    [SerializeField] private GameObject[] scrollOnlyResultObjects;
    [SerializeField] private GameObject coalResetButton;
    [SerializeField] private RectTransform resultInfoContainer;

    [Header("Instructions")]
    [SerializeField] private Image detailPreview;
    [SerializeField] private TMP_Text explanationText;
    [SerializeField] private RectTransform instructionImageRect;
    [SerializeField] private TextMeshProUGUI instructionsText;
    [SerializeField, TextArea] private string selectionInstructions;

    [Header("Results")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Image resultImage;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private string scrollTitle = "Scroll";
    [SerializeField] private string coalTitle = "Coal";

    //properties
    public bool CanStartScan => _selectedIndex >= 0 && !_scanning && _regions.Length > 0;

    private CTOptionSelect[] _spawnedCards = new CTOptionSelect[0];
    private CTScanRegion[] _regions;
    private readonly Vector3[] _corners = new Vector3[4];
    private int _selectedIndex = -1;
    private bool _scanning;
    private int _lastScanFrameIndex = -1;

    //instructions text size
    private const float RESET_TEXT_WIDTH = 276f;
    private const float SCAN_TEXT_WIDTH = 220F;

    private void Awake()
    {
        _regions = new CTScanRegion[regionRects.Length];
        for (int i = 0; i < _regions.Length; i++)
            _regions[i] = new CTScanRegion();

        ResetToSelection();
    }

    private void LateUpdate()
    {
        if (!_scanning)
            return;

        UpdateScanFrame();
        Rect stripBounds = GetTrackBounds(scanStrip);

        for (int i = 0; i < regionRects.Length; i++)
        {
            CTScanRegion region = _regions[i];
            bool touching = stripBounds.Overlaps(GetTrackBounds(regionRects[i]));

            if (touching == region.IsOverlapping)
                continue;

            region.IsOverlapping = touching;
            OnRegionContactChanged(region, touching);
        }
    }

    private Rect GetTrackBounds(RectTransform target)
    {
        target.GetWorldCorners(_corners);

        Vector2 min = scanTrack.InverseTransformPoint(_corners[0]);
        Vector2 max = min;

        for (int i = 1; i < _corners.Length; i++)
        {
            Vector2 point = scanTrack.InverseTransformPoint(_corners[i]);
            min = Vector2.Min(min, point);
            max = Vector2.Max(max, point);
        }

        return Rect.MinMaxRect(min.x, min.y, max.x, max.y);
    }

    public void ResetToSelection()
    {
        _selectedIndex = -1;
        ResetScan();
    }

    public bool TrySelectSpecimen(int index)
    {
        if (index < 0 || index >= specimens.Length || specimens[index] == null)
            return false;

        _selectedIndex = index;
        ResetScan();
        return true;
    }

    public void StartScan()
    {
        if (!CanStartScan)
            return;
        if (_selectedIndex < 0 || _scanning || _regions.Length == 0)
            return;

        ResetScan();
        CTSpecimen specimen = specimens[_selectedIndex];
        SetImage(specimenImage, specimen.specimenImage);
        SetImage(scanPreview, specimen.scanPreview);

        SetImage(detailPreview, specimen.detailPreview);
        explanationText.text = specimen.scanInstructions;

        instructionsText.text = "הזיזו את הסורק לאורך הממצא";
        instructionImageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SCAN_TEXT_WIDTH);
        instructionsText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SCAN_TEXT_WIDTH);
        scanControlsPanel.SetActive(true);
        startContainerPanel.SetActive(true);
        smallPanel.SetActive(true);
        sequencelPanel.SetActive(true);
        scanStrip.gameObject.SetActive(true);
        _scanning = true;
        scanner.SetScanning(true);
        UpdateScanFrame();
    }

    private void UpdateScanFrame()
    {
        if (scanFrames == null || scanFrames.Length == 0)
            return;

        float scannerX = scanTrack.InverseTransformPoint(scanner.transform.position).x;

        //the right edge is 0% all the way to the left edge which is 100%
        float rightToLeft = Mathf.InverseLerp(scanTrack.rect.xMax, scanTrack.rect.xMin, scannerX);
        int frameIndex = Mathf.RoundToInt(rightToLeft * (scanFrames.Length - 1));

        if (frameIndex == _lastScanFrameIndex)
            return;

        _lastScanFrameIndex = frameIndex;
        SetImage(detailPreview, scanFrames[frameIndex]);
    }

    private void ResetScan()
    {
        _lastScanFrameIndex = -1;
        _scanning = false;
        scanner.SetScanning(false);
        scanStrip.gameObject.SetActive(false);
        scanner.ResetPosition();
        StopAllCoroutines();
        foreach (CTScanRegion region in _regions)
        {
            region.Progress = 0f;
            region.IsOverlapping = false;
            region.Routine = null;
        }

        SetImage(specimenImage, null);
        SetImage(scanPreview, null);
        SetImage(detailPreview, null);
        startContainerPanel.SetActive(true);
        scanControlsPanel.SetActive(true);

        instructionsText.text = "הניחו בעדינות את הממצא בסורק ה-CT";
        instructionsText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, RESET_TEXT_WIDTH);
        instructionImageRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, RESET_TEXT_WIDTH);
        explanationText.text = selectionInstructions;
        RefreshSelectionMarks();

        smallPanel.SetActive(false);
        sequencelPanel.SetActive(false);
        resultPanel.SetActive(false);
        UpdateProgress();
    }

    private void OnRegionContactChanged(CTScanRegion region, bool touching)
    {
        if (region.Progress >= 1f)
            return;

        if (region.Routine != null)
        {
            StopCoroutine(region.Routine);
            region.Routine = null;
        }

        if (touching || region.Progress > 0f)
            region.Routine = StartCoroutine(ChangeRegionProgress(region, touching));
    }

    public void BindSidebarCards(CTOptionSelect[] cards)
    {
        _spawnedCards = cards;

        foreach (CTOptionSelect card in _spawnedCards)
        {
            if (card.Id < specimens.Length && specimens[card.Id] != null)
                card.Bind(specimens[card.Id]);
        }

        RefreshSelectionMarks();
    }

    private IEnumerator ChangeRegionProgress(CTScanRegion region, bool touching)
    {
        float target = touching ? 1f : 0f;
        float duration = Mathf.Max(0.01f, touching ? scanSeconds : decaySeconds);

        while (region.Progress != target)
        {
            yield return null;
            region.Progress = Mathf.MoveTowards(region.Progress, target, Time.unscaledDeltaTime / duration);
            bool allRegionsComplete = UpdateProgress();
            bool coalRegionComplete = touching && region.Progress >= 1f && !specimens[_selectedIndex].isScroll;

            if (allRegionsComplete || coalRegionComplete)
            {
                region.Routine = null;
                ShowResult();
                yield break;
            }
        }

        region.Routine = null;
    }

    private bool UpdateProgress()
    {
        float total = 0f;
        bool completed = _regions.Length > 0;
        foreach (CTScanRegion region in _regions)
        {
            total += region.Progress;
            completed &= region.Progress >= 1f;
        }

        float progress = _regions.Length > 0 ? total / _regions.Length : 0f;
        progressSlider.value = progress;
        int percent = completed ? 100 : Mathf.Min(99, Mathf.FloorToInt(progress * 100f));
        progressLabel.text = $"{percent}%";
        return completed;
    }

    private void ShowResult()
    {
        _scanning = false;
        scanner.SetScanning(false);
        StopAllCoroutines();
        smallPanel.SetActive(false);
        sequencelPanel.SetActive(false);
        scanControlsPanel.SetActive(false);
        startContainerPanel.SetActive(false);
        CTSpecimen specimen = specimens[_selectedIndex];
        SetImage(resultImage, specimen.resultImage);
        resultTitle.text = specimen.isScroll ? scrollTitle : coalTitle;
        resultText.text = specimen.resultText;

        //to differentiate between scroll and coal, we will show/hide certain UI elements based on the specimen type
        foreach (GameObject resultObject in scrollOnlyResultObjects)
        {
            resultObject.SetActive(specimen.isScroll);
        }
        coalResetButton.SetActive(!specimen.isScroll);
        resultInfoContainer.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, specimen.isScroll ? 876f : 324f);
        resultPanel.SetActive(true);
    }

    private static void SetImage(Image image, Sprite sprite)
    {
        image.sprite = sprite;
        image.enabled = sprite != null;
    }

    private void RefreshSelectionMarks()
    {
        foreach (CTOptionSelect card in _spawnedCards)
        {
            if (card != null)
                card.SetSelected(card.Id == _selectedIndex);
        }
    }
}
