using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LetterSlot : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private TextMeshProUGUI characterText;
    [SerializeField] private Image underline;
    [SerializeField] private LayoutElement layout;
    [SerializeField] private Image caret;
    [SerializeField] private float caretOffsetX = 20f;

    [Header("Colors")]
    [SerializeField] private Color correctColor;
    [SerializeField] private Color wrongColor;

    public void Initialize(bool isSpace)
    {
        characterText.text = "";
        characterText.richText = false;

        underline.gameObject.SetActive(!isSpace);

        layout.minWidth = 30;
        layout.preferredWidth = 30;
        layout.flexibleWidth = 0;
        caret.gameObject.SetActive(false);
    }

    public void Display(string value, bool correct)
    {
        characterText.text = value;
        characterText.color = correct ? correctColor : wrongColor;

        if (value == " " && !correct)
            characterText.text = "·";
    }

    public void SetCaret(bool active, bool rightToLeft)
    {
        caret.gameObject.SetActive(active);

        if (!active)
            return;

        Vector2 position = caret.rectTransform.anchoredPosition;
        position.x = rightToLeft ? caretOffsetX : -caretOffsetX;
        caret.rectTransform.anchoredPosition = position;
    }
}