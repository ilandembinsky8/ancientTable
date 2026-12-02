using UnityEngine;

[CreateAssetMenu(menuName = "Scrolls/Scan Data")]
public class ScrollScanData : ScriptableObject
{
    public string scrollTitle;
    public Sprite thumbnail;
    public Sprite initialImage;
    public Sprite readableImage;

    public ScanStage[] stages = new ScanStage[4];
    [TextArea(3, 8)] public string cardDetails;

    [Header("Final Exposure Target")]
    [Range(0f, 1f)] public float exposureMin = 0.4f;
    [Range(0f, 1f)] public float exposureMax = 0.6f;

    [Header("Results Content")]
    [TextArea(2, 5)] public string resultsText;
    public string quoteTitle;
    [TextArea(3, 8)] public string quoteText;
    public Sprite blackAndWhiteImage;

    [Header("Sidebar Details")]
    public string site;
    public string compositionType;
    public string writtenLanguage;
    public string period;
    public string handwritingType;
    public string script;
    public string material;
}