using UnityEngine;
using UnityEngine.UI;

public class LegendHandler : MonoBehaviour
{
    [SerializeField] Transform gridContainer;
    [SerializeField] Button legendButtonPrefab;

    public void InitLegendButtons(LegendSO legend)
    {
        // Remove the previous scroll's letters before adding this one's.
        for (int i = gridContainer.childCount - 1; i >= 0; i--)
            Destroy(gridContainer.GetChild(i).gameObject);

        foreach (Sprite item in legend.letterSprites)
        {
            Instantiate<Button>(legendButtonPrefab, gridContainer).image.sprite = item;
        }
    }
}
