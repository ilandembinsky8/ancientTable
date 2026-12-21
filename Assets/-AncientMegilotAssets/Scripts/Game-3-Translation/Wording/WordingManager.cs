using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class WordingManager : MonoBehaviour
{
    [Header("Display")]
    [SerializeField] private Transform slotsParent;
    [SerializeField] private LetterSlot slotPrefab;

    [Header("Keyboards")]
    [SerializeField] private GameObject hebrewKeyboard;
    [SerializeField] private GameObject greekKeyboard;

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
    private readonly List<GameObject> _gaps = new List<GameObject>();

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

            _entered.Add(element);
        }

        RefreshDisplay();
        //CheckAnswer(); //We can keep it as a comment or enable it if we want to make it work automatically to check after each word if we did spell out like we should have or not
    }

    public void DeleteLast()
    {
        if (_transitioning || _entered.Count == 0)
            return;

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
        bool rightToLeft = _currentLanguage == WordingLanguage.Hebrew;
        int position = 0;

        for (int i = 0; i < _slots.Count; i++)
        {
            _slots[i].transform.SetSiblingIndex(rightToLeft ? 0 : position);
            position++;

            if (i < _slots.Count - 1 &&
                _expected[i] != " " && _expected[i + 1] != " ")
            {
                GameObject gap = _gaps[CountGapsBefore(i)];
                gap.transform.SetSiblingIndex(rightToLeft ? 0 : position);
                position++;
            }
        }
    }

    private int CountGapsBefore(int index)
    {
        int count = 0;

        for (int i = 0; i < index; i++)
            if (_expected[i] != " " && _expected[i + 1] != " ")
                count++;

        return count;
    }

    private void RefreshDisplay()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            bool hasInput = i < _entered.Count;
            _slots[i].Display(hasInput ? _entered[i] : "", hasInput && _entered[i] == _expected[i]);
        }
        OnLetterSlotChange.Invoke(_entered.Count);
    }

    public void ClearWord()
    {
        foreach (LetterSlot slot in _slots)
        {
            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }

        foreach (GameObject gap in _gaps)
        {
            gap.SetActive(false);
            Destroy(gap);
        }

        _gaps.Clear();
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

        for (int i = 0; i < _expected.Count; i++)
        {
            bool isSpace = _expected[i] == " ";

            LetterSlot slot = Instantiate(slotPrefab, slotsParent);
            slot.Initialize(isSpace);
            _slots.Add(slot);

            // Add a gap only between two regular characters.
            if (i < _expected.Count - 1 &&!isSpace && _expected[i + 1] != " ")
            {
                var gap = new GameObject("Letter Gap",typeof(RectTransform),typeof(LayoutElement));
                gap.transform.SetParent(slotsParent, false);

                var layout = gap.GetComponent<LayoutElement>();
                layout.minWidth = 6;
                layout.preferredWidth = 6;
                layout.flexibleWidth = 0;

                _gaps.Add(gap);
            }
        }
        ApplyWritingDirection();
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
}