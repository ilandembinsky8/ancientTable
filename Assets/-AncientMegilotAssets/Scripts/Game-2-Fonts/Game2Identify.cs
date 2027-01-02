using UnityEngine;
using UnityEngine.UI;

public class Game2Identify : MonoBehaviour
{
    [SerializeField] Game2Context context;
    [SerializeField] GameObject rulers;
    [SerializeField] GameObject normalImage;
    [SerializeField] Transform zoomedImageContainer;
    [SerializeField] RectTransform blurredImage;
    [SerializeField] SharpImageWindow sharpImageWindowPrefab;
    [SerializeField] RectTransform cursor;

    private ScrollSO _currentScroll;

    private void OnEnable()
    {
        context.WordingManager.OnLetterSlotChange += MoveCursor;
    }

    private void OnDisable()
    {
        context.WordingManager.OnLetterSlotChange -= MoveCursor;
    }

    public void HighlightWords()
    {
        if (_currentScroll == null)
        {
            Debug.LogError("Scroll not assigned");
            return;
        }

        for (int i = zoomedImageContainer.childCount - 1; i > 0; i--)
            Destroy(zoomedImageContainer.GetChild(i).gameObject);

        foreach (Vector4 posAndSize in _currentScroll.targetWordsPosAndSize)
        {
            Instantiate(sharpImageWindowPrefab, zoomedImageContainer).Setup(posAndSize, blurredImage, _currentScroll.imageZoomed);
        }

    }

    public void SetupZoomedImage(ScrollSO scroll)
    {
        _currentScroll = scroll;
        blurredImage.GetComponent<Image>().sprite = _currentScroll.imageZoomed;
        rulers.SetActive(false);
        normalImage.SetActive(false);
        zoomedImageContainer.gameObject.SetActive(true);
        cursor.gameObject.SetActive(true);
    }

    public void HideZoomedImage()
    {
        rulers.SetActive(true);
        normalImage.SetActive(true);
        zoomedImageContainer.gameObject.SetActive(false);
        cursor.gameObject.SetActive(false);
    }

    public void MoveCursor(int charIndex)
    {
        if (_currentScroll == null)
        {
            Debug.LogError("Scroll not assigned");
            return;
        }

        Debug.Log(charIndex);
        cursor.anchoredPosition = _currentScroll.cursorPositions[charIndex];
    }
}
