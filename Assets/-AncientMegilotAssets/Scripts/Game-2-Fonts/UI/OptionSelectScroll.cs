using TMPro;
using UnityEngine;

// Game 2 side-list card. SideScrollHandler spawns it and calls Setup(id); id = index in Game2ContentSO.scrolls.
// Base fields: Option Header Text = scroll title, Select Button = the card's button, Button Text = catalog id badge.
public class OptionSelectScroll : OptionSelectBase
{
    [Header("Option Select Scroll")]
    [SerializeField] Game2ContentSO _content;

    [Header("Texts (optional)")]
    [SerializeField] TextMeshProUGUI _locationText;

    public ScrollSO Scroll { get; private set; }

    public override void Setup(int id)
    {
        base.Setup(id);
        Scroll = _content != null && id >= 0 && id < _content.scrolls.Count ? _content.scrolls[id] : null;

        if (Scroll == null)
        {
            Debug.LogWarning($"[{nameof(OptionSelectScroll)}] No scroll at id {id} on '{name}'.", this);
            return;
        }

        SetText(_optionHeaderText, Scroll.title);
        SetText(_locationText, Scroll.location);
        // Use a left-to-right text object: TMP's RTL mode reverses Latin letters and digits.
        SetText(_buttonText, Scroll.catalogId);
    }

    static void SetText(TextMeshProUGUI textObj, string value)
    {
        if (textObj != null) textObj.text = value;
    }
}
