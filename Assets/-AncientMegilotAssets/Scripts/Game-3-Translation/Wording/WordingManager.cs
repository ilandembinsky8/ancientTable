using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using UnityEngine;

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

    //properties
    public static WordingManager Instance { get; private set; }
    public string CurrentSentence { get; private set; } = "";
    public IReadOnlyList<string> ExpectedCharacters => _expected;
    public IReadOnlyList<string> EnteredCharacters => _entered;

    //private variables
    private readonly List<LetterSlot> _slots = new List<LetterSlot>();
    private readonly List<string> _entered = new List<string>();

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

        for (int i = 0; i < _slots.Count; i++)
        {
            int siblingIndex = rightToLeft ? _slots.Count - 1 - i : i;
            _slots[i].transform.SetSiblingIndex(siblingIndex);
        }
    }

    private void RefreshDisplay()
    {
        for (int i = 0; i < _slots.Count; i++)
        {
            bool hasInput = i < _entered.Count;
            _slots[i].Display(hasInput ? _entered[i] : "", hasInput && _entered[i] == _expected[i]);
        }
    }

    public void ClearWord()
    {
        foreach (LetterSlot slot in _slots)
        {
            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }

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

        foreach (string element in _expected)
        {
            LetterSlot slot = Instantiate(slotPrefab, slotsParent);
            slot.Initialize(element == " ");
            _slots.Add(slot);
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