using UnityEngine;
using UnityEngine.UI;

public class Game2Identify : MonoBehaviour
{
    [SerializeField] GameObject rulers;
    [SerializeField] GameObject normalImage;
    [SerializeField] Transform zoomedImageContainer;
    [SerializeField] RectTransform blurredImage;
    [SerializeField] SharpImageWindow sharpImageWindowPrefab;

    private Sprite _zoomedSprite;

    public void HighlightWords(Vector4[] wordPositions)
    {
        for (int i = zoomedImageContainer.childCount - 1; i > 0; i--)
            Destroy(zoomedImageContainer.GetChild(i).gameObject);

        foreach (Vector4 posAndSize in wordPositions)
        {
            Instantiate(sharpImageWindowPrefab, zoomedImageContainer).Setup(posAndSize, blurredImage, _zoomedSprite);
        }

    }

    public void SetupZoomedImage(Sprite zoomed)
    {
        _zoomedSprite = zoomed;
        blurredImage.GetComponent<Image>().sprite = _zoomedSprite;
        rulers.SetActive(false);
        normalImage.SetActive(false);
        zoomedImageContainer.gameObject.SetActive(true);
    }

    public void HideZoomedImage()
    {
        rulers.SetActive(true);
        normalImage.SetActive(true);
        zoomedImageContainer.gameObject.SetActive(false);
    }
}
