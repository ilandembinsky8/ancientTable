using UnityEngine;
using UnityEngine.UI;

public class LegendKey : MonoBehaviour
{
    [SerializeField] private Image graphic;
    private WordingLanguage language;
    private int id;
    private string letter = string.Empty;

    public void Init(WordingLanguage lng, int letterIndex, Sprite sprite)
    {
        language = lng;
        id = letterIndex;
        graphic.sprite = sprite;
    }

    public void HandleClick()
    {
        if (letter == string.Empty)
            letter = Alphabet.GetLetter(language, id).ToString();
        if (WordingManager.Instance == null)
        {
            Debug.LogError("wording manager is null");
            return;
        }
        WordingManager.Instance.Append(letter);
    }
}
