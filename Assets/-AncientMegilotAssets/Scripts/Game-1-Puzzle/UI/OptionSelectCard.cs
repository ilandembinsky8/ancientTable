using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Game 1 side-list card. SideScrollHandler spawns it and calls Setup(id); id = index in PuzzleContentSO.sets.
// Base fields: Option Header Text = set title, Select Button = the card's button, Button Text = "N חלקים" badge.
public class OptionSelectCard : OptionSelectBase
{
    [Serializable]
    public class ScrollLine
    {
        [Tooltip("Shows numberAndNameEnglish. Use a left-to-right text object.")]
        public TextMeshProUGUI id;
        [Tooltip("Shows \" - \" + nameHebrew.")]
        public TextMeshProUGUI description;
    }

    [Header("Option Select Card")]
    [SerializeField] PuzzleContentSO _content;

    [Header("Texts (optional)")]
    [Tooltip("One line per scroll in the set, top to bottom.")]
    [SerializeField] List<ScrollLine> _lines = new List<ScrollLine>();
    [Tooltip("Text for Button Text. {0} is replaced with the piece count.")]
    [SerializeField] string _piecesFormat = "{0} חלקים";

    public PuzzleSetSO Set { get; private set; }

    public override void Setup(int id)
    {
        base.Setup(id);
        Set = _content != null && id >= 0 && id < _content.sets.Count ? _content.sets[id] : null;

        if (Set == null)
        {
            Debug.LogWarning($"[{nameof(OptionSelectCard)}] No puzzle set at id {id} on '{name}'.", this);
            return;
        }

        if (_optionHeaderText != null) _optionHeaderText.text = Set.title;

        for (int i = 0; i < _lines.Count; i++)
        {
            ScrollData data = i < Set.scrolls.Count && Set.scrolls[i] != null ? Set.scrolls[i].Data : null;
            ScrollLine line = _lines[i];
            if (line.id != null) line.id.text = data != null ? data.numberAndNameEnglish : "";
            if (line.description != null) line.description.text = data != null ? " - " + data.nameHebrew : "";
        }

        if (_buttonText != null)
        {
            string count = Set.PieceCount.ToString();
            // TMP's right-to-left mode reverses digits, so feed them reversed to show them correctly.
            if (_buttonText.isRightToLeftText) count = Reverse(count);
            _buttonText.text = string.Format(_piecesFormat, count);
        }
    }

    static string Reverse(string value)
    {
        char[] chars = value.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }
}
