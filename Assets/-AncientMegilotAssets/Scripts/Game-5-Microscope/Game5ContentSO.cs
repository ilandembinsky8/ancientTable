using System;
using System.Collections.Generic;
using UnityEngine;

// All Game 5 content: the scrolls shown in the side list (card id = index) and the DNA samples to compare against.
[CreateAssetMenu(fileName = "Game5Content", menuName = "Ancient Megilot/Game 5/Content")]
public class Game5ContentSO : ScriptableObject
{
    public List<ScrollDataSO> scrolls = new List<ScrollDataSO>();

    [Tooltip("DNA samples, in the order the rows show them.")]
    public List<DnaAnimal> animals = new List<DnaAnimal>();

    // Returns the animal whose id matches, or null.
    public DnaAnimal GetAnimal(string id)
    {
        foreach (DnaAnimal animal in animals)
            if (animal != null && animal.id == id) return animal;
        return null;
    }
}

[Serializable]
public class DnaAnimal
{
    [Tooltip("Latin name, shown in gold. Scrolls point to it by this id (ScrollData.dnaAnimal).")]
    public string id;
    [Tooltip("Hebrew name, used in the match / no-match texts, e.g. פרה.")]
    public string nameHebrew;
    [Tooltip("Line under the Latin name, e.g. רצף DNA שני - פרה.")]
    public string description;
    public Sprite sequence;
    public Sprite photo;
}
