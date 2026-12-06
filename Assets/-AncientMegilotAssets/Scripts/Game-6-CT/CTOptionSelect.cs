using UnityEngine;
using UnityEngine.UI;

public class CTOptionSelect : OptionSelectBase
{
    [SerializeField] private CTSpecimen specimen;
    [SerializeField] private Image thumbnail;
    [SerializeField] private GameObject selectionMark;

    public CTSpecimen Specimen => specimen;

    public void RefreshCard()
    {
        _optionHeaderText.text = specimen.displayName;
        if (thumbnail != null)
            thumbnail.sprite = specimen.thumbnail;
    }

    public void SetSelected(bool selected)
    {
        if (selectionMark != null)
            selectionMark.SetActive(selected);
    }

    public void Bind(CTSpecimen data)
    {
        specimen = data;
        RefreshCard();
    }
}