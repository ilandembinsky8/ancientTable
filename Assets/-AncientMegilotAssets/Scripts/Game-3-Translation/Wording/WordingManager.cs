using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class WordingManager : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private RectTransform slotsParent;
    [SerializeField] private LetterSlot slotPrefab;
    [SerializeField] private HorizontalLayoutGroup rowPrefab;
    [SerializeField] private RectTransform wordingBackground;

    [Header("Keyboards")]
    [SerializeField] private GameObject hebrewKeyboard;
    [SerializeField] private GameObject greekKeyboard;

    [Header("Layout")]
    [SerializeField] private float characterWidth = 30f;
    [SerializeField] private float spaceWidth = 30f;
    [SerializeField] private float spaceSpacing = 5f;

    //events
    public event Action OnAllSentencesCompleted;
    public static event Action<int> OnLetterSlotChange;

    //properties
    public static WordingManager Instance { get; private set; }
    public string CurrentSentence { get; private set; } = "";
    public IReadOnlyList<string> ExpectedCharacters => _expected;
    public IReadOnlyList<string> EnteredCharacters => _entered;

    //private variables
    private readonly List<LetterSlot> _slots = new List<LetterSlot>();
    private readonly List<string> _entered = new List<string>();
    private readonly List<HorizontalLayoutGroup> _rows = new List<HorizontalLayoutGroup>();

    private List<string> _expected = new List<string>();
    private bool _transitioning;
    private WordingLanguage _currentLanguage;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Append(string value)
    {
        if (_transitioning || _expected.Count == 0 || string.IsNullOrEmpty(value))
            return;

        foreach (string element in Split(value))
        {
            if (_entered.Count >= _expected.Count)
                break;

            // Automatically fill expected spaces.
            if (element != " ")
            {
                while (_entered.Count < _expected.Count && _expected[_entered.Count] == " ")
                    _entered.Add(" ");
            }

            if (_entered.Count >= _expected.Count)
                break;

            _entered.Add(element);
        }
        RefreshDisplay();
    }

    public void DeleteLast()
    {
        if (_transitioning || _entered.Count == 0)
            return;

        //skip the spaces
        while (_entered.Count > 0 && _entered[_entered.Count - 1] == " " && _expected[_entered.Count - 1] == " ")
        {
            _entered.RemoveAt(_entered.Count - 1);
        }

        //and then remove the last character
        if (_entered.Count > 0)
            _entered.RemoveAt(_entered.Count - 1);

        RefreshDisplay();
    }

    public void Clear()
    {
        if (_transitioning)
            return;

        _entered.Clear();
        RefreshDisplay();
    }

    public void CheckAnswer()
    {
        if (_transitioning || _expected.Count == 0 || _entered.Count != _expected.Count)
            return;

        for (int i = 0; i < _expected.Count; i++)
        {
            if (_entered[i] != _expected[i])
                return;
        }

        _transitioning = true;
        OnAllSentencesCompleted?.Invoke();
    }

    public void SetLanguage(WordingLanguage language)
    {
        if (language != WordingLanguage.Hebrew && language != WordingLanguage.Greek)
            return;

        hebrewKeyboard.SetActive(false);
        greekKeyboard.SetActive(false);

        _currentLanguage = language;

        switch (language)
        {
            case WordingLanguage.Hebrew:
                hebrewKeyboard.SetActive(true);
                break;

            case WordingLanguage.Greek:
                greekKeyboard.SetActive(true);
                break;
        }

        ApplyWritingDirection();
    }

    private void ApplyWritingDirection()
    {
        foreach (var row in _rows)
            row.reverseArrangement = _currentLanguage == WordingLanguage.Hebrew;
    }

    private void BuildRows()
    {
        var column = slotsParent.GetComponent<VerticalLayoutGroup>();
        float available = slotsParent.rect.width - column.padding.horizontal - rowPrefab.padding.horizontal;
        float spacing = rowPrefab.spacing;
        //the layout group adds some space on both sides of the interior space, so we need to add that to the width of the space itself
        float blankWidth = Mathf.Max(0, spaceWidth + 2 * (spaceSpacing - spacing));
        var row = AddRow();
        float used = 0;
        int pendingSpaces = 0;

        for (int i = 0; i < _expected.Count; i++)
        {
            bool space = _expected[i] == " ";
            if (!space)
            {
                bool wordStart = i == 0 || pendingSpaces > 0;
                float needed = wordStart ? GetWordWidth(i) : characterWidth;
                float gap = spacing + pendingSpaces * (blankWidth + spacing);
                if (used > 0 && used + gap + needed > available)
                {
                    row = AddRow();
                    used = 0;
                }

                //keep wrap spaces in the answer, but omit them from both row edges
                if (used > 0)
                {
                    for (int j = i - pendingSpaces; j < i; j++)
                        _slots[j].gameObject.SetActive(true);

                    used += gap;
                }
                pendingSpaces = 0;
                used += characterWidth;
            }

            LetterSlot slot = Instantiate(slotPrefab, row.transform);
            slot.Initialize(space);
            var layout = slot.GetComponent<LayoutElement>();
            layout.minWidth = layout.preferredWidth = space ? blankWidth : characterWidth;
            _slots.Add(slot);
            if (space)
            {
                slot.gameObject.SetActive(false);
                pendingSpaces++;
            }
        }

        ApplyWritingDirection();
        float height = _rows.Count * rowPrefab.GetComponent<LayoutElement>().preferredHeight + (_rows.Count - 1) * column.spacing + column.padding.vertical;
        SetPanelHeight(height);
    }

    private HorizontalLayoutGroup AddRow()
    {
        var row = Instantiate(rowPrefab, slotsParent);
        _rows.Add(row);
        return row;
    }

    private void SetPanelHeight(float height)
    {
        //grow the panel by the differences between the new height and old one, multiplied by the pivot.y value (0 = bottom, 1 = top, 0.5 = center)
        var panel = (RectTransform)transform;
        float delta = height - panel.rect.height;
        panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        panel.anchoredPosition += Vector2.up * (delta * panel.pivot.y);
        if (wordingBackground != null)
            wordingBackground.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
    }

    private void RefreshDisplay()
    {
        int caretIndex = _entered.Count;

        while (caretIndex < _slots.Count && (_expected[caretIndex] == " " || !_slots[caretIndex].gameObject.activeSelf))
            caretIndex++;

        for (int i = 0; i < _slots.Count; i++)
        {
            bool hasInput = i < _entered.Count;
            _slots[i].Display(hasInput ? _entered[i] : "", hasInput && _entered[i] == _expected[i]);

            bool rightToLeft = _currentLanguage == WordingLanguage.Hebrew;
            _slots[i].SetCaret(i == caretIndex, rightToLeft);
        }

        OnLetterSlotChange?.Invoke(_entered.Count);
    }

    public void ClearWord()
    {
        foreach (var row in _rows)
        {
            row.gameObject.SetActive(false);
            Destroy(row.gameObject);
        }

        _rows.Clear();
        SetPanelHeight(rowPrefab.GetComponent<LayoutElement>().preferredHeight);
        _slots.Clear();
        _entered.Clear();
        _expected.Clear();

        CurrentSentence = "";
        _transitioning = false;
    }

    public void SetWord(string word)
    {
        ClearWord();

        if (string.IsNullOrWhiteSpace(word))
            return;

        CurrentSentence = word.Normalize(NormalizationForm.FormC);
        _expected = Split(CurrentSentence);

        BuildRows();
        RefreshDisplay();
    }

    private static List<string> Split(string value)
    {
        var result = new List<string>();
        var enumerator = StringInfo.GetTextElementEnumerator(value.Normalize(NormalizationForm.FormC));

        while (enumerator.MoveNext())
            result.Add(enumerator.GetTextElement());

        return result;
    }

    private float GetWordWidth(int startIndex)
    {
        int count = 0;

        for (int i = startIndex; i < _expected.Count; i++)
        {
            if (_expected[i] == " ")
                break;

            count++;
        }

        return count * characterWidth + Mathf.Max(0, count - 1) * rowPrefab.spacing;
    }
}