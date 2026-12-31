using UnityEngine;
using TMPro;
using System;

public class SpeechBubble : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] RectTransform rect;

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void MoveTo(Vector2 pos)
    {
        rect.anchoredPosition = pos;
    }
}
