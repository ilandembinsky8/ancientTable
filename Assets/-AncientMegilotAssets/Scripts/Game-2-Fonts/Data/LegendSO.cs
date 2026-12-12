using System.Collections.Generic;
using UnityEngine;

// One legend for a script type
[CreateAssetMenu(fileName = "Legend", menuName = "Ancient Megilot/Game 2/Legend")]
public class LegendSO : ScriptableObject
{
    public WordingLanguage language;
    public List<Sprite> letterSprites;
}
