using UnityEngine;

[CreateAssetMenu(menuName = "CT/Specimen")]
public class CTSpecimen : ScriptableObject
{
    public string displayName;
    public Sprite thumbnail;

    public Sprite specimenImage;//large specimen in the scanner
    public Sprite scanPreview;//first upper preview
    public Sprite detailPreview;//second upper preview

    [TextArea] public string scanInstructions;

    public bool isScroll;
    public Sprite resultImage;
    [TextArea] public string resultText;
}