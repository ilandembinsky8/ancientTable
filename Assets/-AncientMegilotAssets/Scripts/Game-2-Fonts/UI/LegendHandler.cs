using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LegendHandler : MonoBehaviour
{
    [SerializeField] Game2Context context;
    [SerializeField] Transform gridContainer;
    [SerializeField] LegendKey legendButtonPrefab;
    [SerializeField] TextMeshProUGUI fontDisplayNameText;

    public void InitLegendButtons(ScriptTypeSO scriptType)
    {
        fontDisplayNameText.text = scriptType.displayName;

        // Remove the previous scroll's letters before adding this one's.
        for (int i = gridContainer.childCount - 1; i >= 0; i--)
            Destroy(gridContainer.GetChild(i).gameObject);

        for (int i = 0; i < scriptType.legend.letterSprites.Count; i++)
        {
            LegendKey legendKey = Instantiate(legendButtonPrefab, gridContainer);
            legendKey.Init(scriptType.legend.language, i + 1, scriptType.legend.letterSprites[i], context);
        }
    }
}
