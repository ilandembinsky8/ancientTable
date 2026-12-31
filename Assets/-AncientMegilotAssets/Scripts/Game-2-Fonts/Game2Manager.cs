using UnityEngine;

public class Game2Manager : GameManagerBase
{
    [Header("Game 2")]
    [SerializeField] GameObject leftContainer;
    [SerializeField] GameObject translationGameContainer;
    [SerializeField] GameObject fontSelectContainer;
    [SerializeField] GameObject keyboardOverlay;
    [SerializeField] PopupWindow endScreenPopup;
    [SerializeField] Game2ContentSO content;
    [SerializeField] FontScrollHandler fontScrollHandler;
    [SerializeField] ScrollCenterScaler fontWheel;
    [Tooltip("Lens over the scroll. On only while identifying the script type (זיהוי סוג כתב).")]
    [SerializeField] ScrollMagnifier scrollMagnifier;

    [SerializeField] LegendHandler legendHandler;
    [SerializeField] WordingManager wordingManager;

    [SerializeField] Game2Identify game2Identify;
    [SerializeField] SpeechBubbleManager speechBubbleManager;
    ScrollSO _currentScroll;

    protected override void OnEnable()
    {
        base.OnEnable();
        wordingManager.OnAllSentencesCompleted += EndScreen;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        wordingManager.OnAllSentencesCompleted -= EndScreen;
    }

    protected override void Start()
    {
        base.Start();
        GameStart();
        //game2Identify = _gameMainPrefab.GetComponent<Game2Identify>();
        //game2Identify.GetHighlightsButton().onClick.AddListener(StartTranslateSegment);
        fontScrollHandler.GetHighlightsButton().onClick.AddListener(StartTranslateSegment);
    }

    // id = index of the chosen scroll in content.scrolls (same order as the side cards).
    protected override void OnAnyLevelOptionSelected(int id)
    {
        if (_isGameVariationSelected) return;
        base.OnAnyLevelOptionSelected(id);
        if (content == null || id < 0 || id >= content.scrolls.Count) return;
        ResetToIdentify();
        _currentScroll = content.scrolls[id];
        fontScrollHandler.ShowScroll(_currentScroll);
    }

    // A new scroll was chosen: back to the font choice, whatever step the last scroll reached.
    void ResetToIdentify()
    {
        fontSelectContainer.SetActive(true);
        legendHandler.gameObject.SetActive(false);
        keyboardOverlay.SetActive(false);
        game2Identify.HideZoomedImage();
        fontScrollHandler.HideHighlights();
        if (fontWheel != null) fontWheel.ResetToStart(); // the font list opens from its first row again
        SetMagnifier(true);
    }

    void SetMagnifier(bool on)
    {
        if (scrollMagnifier != null) scrollMagnifier.enabled = on; // disabled = no pointer events, lens hidden
    }

    public void GameStart()
    {
        _defaultMainIntroductionContainer.gameObject.SetActive(true);

        DeactivatePanels();
        SetMagnifier(true);
    }

    private void DeactivatePanels()
    {
        leftContainer.SetActive(false);
        fontSelectContainer.SetActive(true);
        legendHandler.gameObject.SetActive(false);
        _gameMainPrefab.SetActive(false);
        keyboardOverlay.SetActive(false);
        endScreenPopup.DeactivatePopUp();
        game2Identify.HideZoomedImage();
        fontScrollHandler.HideHighlights();
        speechBubbleManager.HideAll();
    }

    public void StartIdentify() //show scroll, magnifier and font selector
    {
        _defaultMainIntroductionContainer.gameObject.SetActive(false);
        leftContainer.SetActive(true);
        _gameMainPrefab.SetActive(true);
        speechBubbleManager.MoveGlassSB.Show();
    }

    public void StartTranslate() //show legend and segments to translate
    {
        //game2Identify.ShowHighlights();
        SetMagnifier(false); // the lens is only for identifying the script
        fontScrollHandler.ShowHighlights();
        ShowLegend(_currentScroll.correctScript);
        speechBubbleManager.CorrectFontSB.Show();
        //translationGameContainer.SetActive(true);
    }

    public void StartTranslateSegment() //pull keyboard overlay and focus on segment
    {
        fontScrollHandler.HideHighlights();
        game2Identify.SetupZoomedImage(_currentScroll);
        game2Identify.HighlightWords();
        wordingManager.SetLanguage(_currentScroll.correctScript.legend.language);
        wordingManager.SetWord(_currentScroll.targetSentence);
        keyboardOverlay.SetActive(true);
    }

    public void EndScreen() //lower keyboard
    {
        game2Identify.HideZoomedImage();
        keyboardOverlay.SetActive(false);
        ScrollDataGame2 completedPuzzleData = _currentScroll.Data;

        endScreenPopup.ActivatePopUp("המשיכו במלאכת הפענוח", completedPuzzleData.info, completedPuzzleData.nameHebrew,
    completedPuzzleData.codeName, completedPuzzleData.translation, completedPuzzleData.translationHeader,
    completedPuzzleData.handwritingType, completedPuzzleData.site, completedPuzzleData.script,
    completedPuzzleData.language, completedPuzzleData.material, completedPuzzleData.period);

    }

    public void RestartGame()
    {
        Start();
    }

    public void HandleWrongFont()
    {
        speechBubbleManager.WrongFontSB.Show();
    }

    void ShowLegend(ScriptTypeSO scriptType)
    {
        legendHandler.InitLegendButtons(scriptType);
        fontSelectContainer.SetActive(false); // the font list makes way for the legend
        legendHandler.gameObject.SetActive(true);
    }

    protected override void OnGameEnded()
    {
        DeactivatePanels();
        base.OnGameEnded();
    }
}
