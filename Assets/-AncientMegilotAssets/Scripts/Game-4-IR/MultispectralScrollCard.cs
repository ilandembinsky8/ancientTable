using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MultispectralScrollCard : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image preview;
    [SerializeField] private TMP_Text title;

    [SerializeField] private GameObject selectedOutline;
    [SerializeField] private GameObject detailsPanel;
    [SerializeField] private TMP_Text detailsText;
    [SerializeField] private LayoutElement cardLayout;
    [SerializeField] private float collapsedHeight = 140f;
    [SerializeField] private float expandedHeight = 220f;

    public void Bind(ScrollScanData data)
    {
        preview.sprite = data != null ? data.initialImage : null;
        preview.enabled = preview.sprite != null;
        preview.preserveAspect = true;

        detailsText.text = data != null ? data.cardDetails : "";
        SetSelected(false);

        title.text = data != null ? data.scrollTitle : "";
        button.interactable = preview.sprite != null;
    }

    public void SetSelected(bool selected)
    {
        selectedOutline.SetActive(selected);
        detailsPanel.SetActive(selected);
        cardLayout.preferredHeight = selected ? expandedHeight : collapsedHeight;
    }
}