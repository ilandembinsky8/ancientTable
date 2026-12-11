using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LegendHandler : MonoBehaviour
{
    [SerializeField] Transform gridContainer;
    [SerializeField] Button legendButtonPrefab;
    [SerializeField] TextMeshProUGUI fontDisplayNameText;

    public void InitLegendButtons(ScriptTypeSO scriptType)
    {
        fontDisplayNameText.text = scriptType.displayName;

        // Remove the previous scroll's letters before adding this one's.
        for (int i = gridContainer.childCount - 1; i >= 0; i--)
            Destroy(gridContainer.GetChild(i).gameObject);

        foreach (Sprite item in scriptType.legend.letterSprites)
        {
            Instantiate<Button>(legendButtonPrefab, gridContainer).image.sprite = item;
        }
    }
}
