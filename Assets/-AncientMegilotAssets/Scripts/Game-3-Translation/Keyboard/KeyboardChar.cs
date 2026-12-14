using TMPro;
using UnityEngine;

public class KeyboardChar : MonoBehaviour
{
    [Header("Label")]
    [SerializeField] private string label;
    [SerializeField] private TextMeshProUGUI charText;

    [Header("Alphabet Mapping")]
    [SerializeField] private WordingLanguage language;
    [SerializeField, Min(0)] private int alphabetIndex;

    //properties
    public string Label => label;
    public string InputValue => alphabetIndex == 0 ? label : Alphabet.GetLetter(language, alphabetIndex).ToString();
    
    
    public void SetFont(TMP_FontAsset font)
    {
        if (charText != null && font != null)
            charText.font = font;
    }

    public void SetFontSize(float size)
    {
        if (charText != null && size > 0)
            charText.fontSize = size;
    }

    private void OnValidate()
    {
        if (charText == null)
            charText = GetComponentInChildren<TextMeshProUGUI>(true);

        if (charText != null)
            charText.text = label;
    }
}