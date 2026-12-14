using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Game 5: pick a scroll, compare its DNA with the samples, pick the matching animal.
// Right pick -> match panel (scroll info). Wrong pick -> no-match panel ("נסו שנית" goes back to the samples).
public class Game5Manager : GameManagerBase
{
    [Header("Game 5")]
    [SerializeField] Game5ContentSO _content;

    [Header("Panels")]
    [SerializeField] GameObject _selectAnimalPanel;
    [SerializeField] GameObject _matchPanel;
    [SerializeField] GameObject _noMatchPanel;

    [Header("Microscope")]
    [Tooltip("Zoom images that switch to the selected scroll's animal stages.")]
    [SerializeField] List<SpecimenStageScroller> _microscopes = new List<SpecimenStageScroller>();

    [Header("Samples")]
    [Tooltip("The sample rows, filled from Content.animals in the same order.")]
    [SerializeField] List<AnimalOption> _animalOptions = new List<AnimalOption>();

    [Header("Match panel")]
    [SerializeField] TextMeshProUGUI _matchTitleText;
    [SerializeField] TextMeshProUGUI _matchInfoText;
    [SerializeField] AnimalOption _matchAnimal;
    [Tooltip("{0} = the animal's Hebrew name.")]
    [SerializeField] string _matchTitleFormat = "נמצאה התאמה גנטית ל: {0}";

    [Header("No-match panel")]
    [SerializeField] TextMeshProUGUI _noMatchText;
    [Tooltip("{0} = the picked animal's Hebrew name.")]
    [SerializeField, TextArea(3, 6)] string _noMatchFormat =
        "גם עור {0} שימש להכנת הקלף אך המגילה שלפניכם עשויה מחומר אחר\n\nהדגימה שבחרתם אינה תואמת לרצף ה־DNA של המגילה. השוו שוב בין הרצפים ובחרו דגימה אחרת.";

    ScrollDataSO _scroll;

    protected override void OnEnable()
    {
        base.OnEnable();
        foreach (AnimalOption option in _animalOptions)
            if (option != null) option.OnSelected += OnAnimalPicked;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        foreach (AnimalOption option in _animalOptions)
            if (option != null) option.OnSelected -= OnAnimalPicked;
    }

    protected override void Start()
    {
        base.Start();
        if (_content == null) return;
        for (int i = 0; i < _animalOptions.Count; i++)
            if (_animalOptions[i] != null) _animalOptions[i].Show(i < _content.animals.Count ? _content.animals[i] : null);
    }

    // id = index of the chosen scroll in Content.scrolls (same order as the side cards).
    protected override void OnAnyLevelOptionSelected(int id)
    {
        base.OnAnyLevelOptionSelected(id);
        _scroll = _content != null && id >= 0 && id < _content.scrolls.Count ? _content.scrolls[id] : null;
        ShowPanel(_selectAnimalPanel);

        ScrollData data = _scroll != null ? _scroll.Data : null;
        DnaAnimal animal = data != null ? _content.GetAnimal(data.dnaAnimal) : null;
        foreach (SpecimenStageScroller microscope in _microscopes)
            if (microscope != null) microscope.SetStages(animal != null ? animal.stages : null);
    }

    protected override void TryStartGame()
    {
        base.TryStartGame();
        ShowPanel(_selectAnimalPanel);
    }

    void OnAnimalPicked(string animalId)
    {
        ScrollData data = _scroll != null ? _scroll.Data : null;
        if (data == null) return;

        DnaAnimal picked = _content.GetAnimal(animalId);
        if (animalId == data.dnaAnimal)
        {
            SetText(_matchTitleText, string.Format(_matchTitleFormat, picked != null ? picked.nameHebrew : animalId));
            SetText(_matchInfoText, data.info);
            if (_matchAnimal != null) _matchAnimal.Show(picked);
            ShowPanel(_matchPanel);
        }
        else
        {
            SetText(_noMatchText, string.Format(_noMatchFormat, picked != null ? picked.nameHebrew : animalId));
            ShowPanel(_noMatchPanel);
        }
    }

    void ShowPanel(GameObject panel)
    {
        if (_selectAnimalPanel != null) _selectAnimalPanel.SetActive(panel == _selectAnimalPanel);
        if (_matchPanel != null) _matchPanel.SetActive(panel == _matchPanel);
        if (_noMatchPanel != null) _noMatchPanel.SetActive(panel == _noMatchPanel);
    }

    static void SetText(TextMeshProUGUI textObj, string value)
    {
        if (textObj != null) textObj.text = AnimalOption.ForRtl(textObj, value);
    }
}
