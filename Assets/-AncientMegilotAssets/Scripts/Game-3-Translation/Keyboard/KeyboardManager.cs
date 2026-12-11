using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class KeyboardManager : MonoBehaviour
{
    [Header("Regular Letter Keys Only")]
    [SerializeField] private List<KeyboardChar> keyboardChars;
    [SerializeField] private TMP_FontAsset keyboardFont;
    [SerializeField] private float fontSize = 60;

    public void Append(string value)
    {
        WordingManager.Instance.Append(value);
    }

    public void DeleteLast()
    {
        WordingManager.Instance.DeleteLast();
    }

    public void Clear()
    {
        WordingManager.Instance.Clear();
    }

    public void CheckAnswer()
    {
        WordingManager.Instance.CheckAnswer();
    }

    private void OnValidate()
    {
        if (keyboardChars == null)
            return;

        foreach (KeyboardChar character in keyboardChars)
        {
            if (character == null)
                continue;

            character.SetFont(keyboardFont);
            character.SetFontSize(fontSize);
        }
    }
}