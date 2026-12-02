using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MultispectralScrollCard : OptionSelectBase
{
    [SerializeField] private Image preview;

    [SerializeField] private GameObject selectedOutline;
    [SerializeField] private GameObject detailsPanel;
    [SerializeField] private LayoutElement cardLayout;
    [SerializeField] private float collapsedHeight = 140f;
    [SerializeField] private float expandedHeight = 220f;

    [Header("Detail Values")]
    [SerializeField] private TMP_Text siteValue;
    [SerializeField] private TMP_Text compositionTypeValue;
    [SerializeField] private TMP_Text writtenLanguageValue;
    [SerializeField] private TMP_Text periodValue;
    [SerializeField] private TMP_Text handwritingTypeValue;
    [SerializeField] private TMP_Text scriptValue;
    [SerializeField] private TMP_Text materialValue;

    public void Bind(ScrollScanData data)
    {
        preview.sprite = data != null ? data.initialImage : null;
        preview.enabled = preview.sprite != null;
        preview.preserveAspect = true;

        siteValue.text = data != null ? data.site : null ?? "";
        compositionTypeValue.text = data != null ? data.compositionType : null ?? "";
        writtenLanguageValue.text = data != null ? data.writtenLanguage : null ?? "";
        periodValue.text = data != null ? data.period : null ?? "";
        handwritingTypeValue.text = data != null ? data.handwritingType : null ?? "";
        scriptValue.text = data != null ? data.script : null ?? "";
        materialValue.text = data != null ? data.material : null ?? "";

        SetSelected(false);

        _optionHeaderText.text = data != null ? data.scrollTitle : "";
        _selectButton.interactable = preview.sprite != null;
    }

    public void SetInteractable(bool interactable)
    {
        _selectButton.interactable = interactable && preview.sprite != null;
    }

    public void SetSelected(bool selected)
    {
        selectedOutline.SetActive(selected);
        detailsPanel.SetActive(selected);
        cardLayout.preferredHeight = selected ? expandedHeight : collapsedHeight;
    }
}