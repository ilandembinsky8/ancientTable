using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

// One scroll the player can pick to decipher.
[CreateAssetMenu(fileName = "Scroll", menuName = "Ancient Megilot/Game 2/Scroll")]
public class ScrollSO : ScriptableObject
{
    [Tooltip("e.g. \"איגרת בר כוכבא\".")]
    public string title;

    [Tooltip("e.g. \"מערת קומראן 4\".")]
    public string location;

    [Tooltip("Catalog id in logical order, e.g. \"Hev 57\".")]
    public string catalogId;

    [Tooltip("Scroll image shown in the main area.")]
    public Sprite image;

    public Sprite imageZoomed;

    public Vector2[] cursorPositions;

    [Tooltip("Position of highlights indicating words to decipher")]
    public Vector2[] highlightPositions;

    [Tooltip("The script the player must choose to win.")]
    public ScriptTypeSO correctScript;

    public string targetSentence;

    public Vector4[] targetWordsPosAndSize;

    [Tooltip("JSON with the ScrollData fields.")]
    [SerializeField] TextAsset _json;

    ScrollDataGame2 _data;

    // Parsed from the JSON on first access.
    public ScrollDataGame2 Data
    {
        get
        {
            if (_data == null && _json != null) _data = JsonUtility.FromJson<ScrollDataGame2>(_json.text);
            return _data;
        }
    }

    // Re-read the JSON after it was changed in the Inspector.
    void OnValidate()
    {
        _data = null;
    }


    public bool IsCorrect(ScriptTypeSO script) => script != null && script == correctScript;
}
