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

    Game2Identify game2Identify;
    bool identifying;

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
        base.OnAnyLevelOptionSelected(id);
        if (content == null || id < 0 || id >= content.scrolls.Count) return;
        ResetToIdentify();
        fontScrollHandler.ShowScroll(content.scrolls[id]);
    }

    // A new scroll was chosen: back to the font choice, whatever step the last scroll reached.
    void ResetToIdentify()
    {
        fontSelectContainer.SetActive(true);
        legendHandler.gameObject.SetActive(false);
        keyboardOverlay.SetActive(false);
        fontScrollHandler.HideHighlights();
        if (fontWheel != null) fontWheel.ClearSelection();
        SetMagnifier(true);
    }

    void SetMagnifier(bool on)
    {
        if (scrollMagnifier != null) scrollMagnifier.enabled = on; // disabled = no pointer events, lens hidden
    }

    public void GameStart()
    {
        _defaultMainIntroductionContainer.gameObject.SetActive(true);

        leftContainer.SetActive(false);
        fontSelectContainer.SetActive(true);
        legendHandler.gameObject.SetActive(false);
        _gameMainPrefab.SetActive(false);
        keyboardOverlay.SetActive(false);
        endScreenPopup.DeactivatePopUp();
        SetMagnifier(true);
        //endScreenPopup.SetActive(false);
    }

    public void StartIdentify() //show scroll, magnifier and font selector
    {
        _defaultMainIntroductionContainer.gameObject.SetActive(false);
        leftContainer.SetActive(true);
        _gameMainPrefab.SetActive(true);

        identifying = true;
    }

    public void StartTranslate() //show legend and segments to translate
    {
        //game2Identify.ShowHighlights();
        SetMagnifier(false); // the lens is only for identifying the script
        fontScrollHandler.ShowHighlights();
        ShowLegend(fontScrollHandler.CurrentScroll.correctScript);
        //translationGameContainer.SetActive(true);
    }

    public void StartTranslateSegment() //pull keyboard overlay and focus on segment
    {
        wordingManager.SetLanguage(fontScrollHandler.CurrentScroll.correctScript.legend.language);
        wordingManager.SetWord("A");
        keyboardOverlay.SetActive(true);
    }

    public void EndScreen() //lower keyboard
    {
        keyboardOverlay.SetActive(false);
        ScrollDataGame2 completedPuzzleData = fontScrollHandler.CurrentScroll.Data;

        endScreenPopup.ActivatePopUp("המשיכו במלאכת הפענוח", completedPuzzleData.info, completedPuzzleData.nameHebrew,
    completedPuzzleData.codeName, completedPuzzleData.translation, completedPuzzleData.translationHeader,
    completedPuzzleData.handwritingType, completedPuzzleData.site, completedPuzzleData.script,
    completedPuzzleData.language, completedPuzzleData.material, completedPuzzleData.period);

    }

    public void RestartGame()
    {
        Start();
    }

    void ShowLegend(ScriptTypeSO scriptType)
    {
        legendHandler.InitLegendButtons(scriptType);
        fontSelectContainer.SetActive(false); // the font list makes way for the legend
        legendHandler.gameObject.SetActive(true);
    }

    void ShowKeyboard()
    {

    }
}
