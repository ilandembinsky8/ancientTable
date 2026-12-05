using UnityEngine;
using UnityEngine.UI;

public class LegendHandler : MonoBehaviour
{
    [SerializeField] Transform gridContainer;
    [SerializeField] Button legendButtonPrefab;

    public void InitLegendButtons(LegendSO legend)
    {
        foreach (Sprite item in legend.letterSprites)
        {
            Instantiate<Button>(legendButtonPrefab, gridContainer).image.sprite = item;
        }
    }
}
