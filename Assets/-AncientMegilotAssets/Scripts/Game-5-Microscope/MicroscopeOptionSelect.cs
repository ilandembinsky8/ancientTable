using UnityEngine;
using TMPro;
using UnityEngine.UI;

// Game 5 side-list card. SideScrollHandler spawns it and calls Setup(id); id = index in Game5ContentSO.scrolls.
// Base fields: Option Header Text = scroll name in Hebrew.
public class MicroscopeOptionSelect : OptionSelectBase
{
    [Header("Microscope Option Select")]
    [SerializeField] Game5ContentSO _content;

    [Header("Microscope Select UI")]
    [SerializeField] protected Image _scrollImage;
    [SerializeField] protected TextMeshProUGUI _optionHeaderNumber;
    [SerializeField] protected TextMeshProUGUI _optionSiteName;
    [SerializeField] protected TextMeshProUGUI _optionHandWritingName;
    [SerializeField] protected TextMeshProUGUI _optionDialectName;
    [SerializeField] protected TextMeshProUGUI _optionLanguageName;
    [SerializeField] protected TextMeshProUGUI _optionLanguageTypeName;
    [SerializeField] protected TextMeshProUGUI _optionMaterialName;
    [SerializeField] protected TextMeshProUGUI _optionTimeName;

    public ScrollDataSO Scroll { get; private set; }

    public override void Setup(int id)
    {
        base.Setup(id);
        Scroll = _content != null && id >= 0 && id < _content.scrolls.Count ? _content.scrolls[id] : null;
        ScrollData data = Scroll != null ? Scroll.Data : null;

        if (data == null)
        {
            Debug.LogWarning($"[{nameof(MicroscopeOptionSelect)}] No scroll at id {id} on '{name}'.", this);
            return;
        }

        SetText(_optionHeaderText, data.nameHebrew);
        SetText(_optionHeaderNumber, data.numberAndNameEnglish);
        SetText(_optionSiteName, data.site);
        SetText(_optionHandWritingName, data.handwritingType);
        SetText(_optionDialectName, data.compositionType);
        SetText(_optionLanguageName, data.language);
        SetText(_optionLanguageTypeName, data.script);
        SetText(_optionMaterialName, data.material);
        SetText(_optionTimeName, data.period);

        if (_scrollImage != null && Scroll.image != null) _scrollImage.sprite = Scroll.image;
    }

    static void SetText(TextMeshProUGUI textObj, string value)
    {
        if (textObj != null) textObj.text = value;
    }
}
