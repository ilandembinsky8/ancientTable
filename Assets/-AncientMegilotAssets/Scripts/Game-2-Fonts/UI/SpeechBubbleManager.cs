using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class SpeechBubbleManager : MonoBehaviour
{
    const string MOVE_GLASS = "גררו את הזכוכית המגדלת כדי להתבונן באותיות מקרוב";
    const string WRONG_FONT = "הכתב שנבחר אינו תואם לממצא. בחנו שוב את צורת האותיות על המגילה, ובחרו בסרגל המתאים";
    const string CORRECT_FONT = "הכתב שנבחר תואם לממצא. כעת פענחו את הכתוב במגילה.";

    [SerializeField] Game2Context context;
    [SerializeField] SpeechBubble speechBubblePrefab;
    [SerializeField] SpeechBubble[] speechBubbles;

    public SpeechBubble MoveGlassSB => speechBubbles[0];
    public SpeechBubble WrongFontSB => speechBubbles[1];
    public SpeechBubble CorrectFontSB => speechBubbles[2];

    private void OnEnable()
    {
        context.HighlightsManager.OnHighlightPlaced += OnHighlightPlaced;
        context.OnQuadrantPressed += HandleQuadrantPressed;
    }

    private void OnDisable()
    {
        context.HighlightsManager.OnHighlightPlaced -= OnHighlightPlaced;
        context.OnQuadrantPressed -= HandleQuadrantPressed;
    }

    private void OnHighlightPlaced(Vector2 position)
    {
        CorrectFontSB.MoveTo(position * new Vector2(1, -1) + new Vector2(501, -92));
        CorrectFontSB.Show();
    }

    private void HandleQuadrantPressed(Vector2 _, int __)
    {
        HideAll();
    }

    public void HideAll()
    {
        foreach (SpeechBubble sb in speechBubbles)
        {
            if (sb.gameObject.activeInHierarchy) sb.Hide();
        }
    }
}
