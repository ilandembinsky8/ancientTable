using UnityEngine;
using UnityEngine.UI;

public class LegendKey : MonoBehaviour
{
    [SerializeField] private Image graphic;
    private WordingLanguage language;
    private int id;
    private string letter = string.Empty;
    private Game2Context context;

    public void Init(WordingLanguage lng, int letterIndex, Sprite sprite, Game2Context context)
    {
        language = lng;
        id = letterIndex;
        graphic.sprite = sprite;
        this.context = context;
    }

    public void HandleClick()
    {
        if (letter == string.Empty)
            letter = Alphabet.GetLetter(language, id).ToString();
        if (context == null || context.WordingManager == null)
        {
            Debug.LogError("wording manager is null");
            return;
        }
        context.WordingManager.Append(letter);
    }
}
