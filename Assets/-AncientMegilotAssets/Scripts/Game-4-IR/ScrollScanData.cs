using UnityEngine;

[CreateAssetMenu(menuName = "Scrolls/Scan Data")]
public class ScrollScanData : ScriptableObject
{
    public string scrollTitle;

    [Header("Scan Images")]
    [Tooltip("Used for both the sidebar card and the starting scan preview")]
    public Sprite initialImage;

    [Tooltip("Images shown after each wavelength checkmark. Match the order of Stages")]
    public Sprite[] stageImages = new Sprite[4];

    [Tooltip("Final image shown after the exposure check is complete")]
    public Sprite readableImage;

    [Header("Scan Stages")]
    public ScanStage[] stages = new ScanStage[4];

    [Header("Results Content")]
    [TextArea(2, 5)] public string resultsText;
    public string quoteTitle;
    [TextArea(3, 8)] public string quoteText;
    public Sprite blackAndWhiteImage;

    [Header("Sidebar Details")]
    [TextArea(3, 8)] public string cardDetails;
    public string site;
    public string compositionType;
    public string writtenLanguage;
    public string period;
    public string handwritingType;
    public string script;
    public string material;
}