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
    [Tooltip("Microscope zoom stages for this animal's skin, from the whole scroll (first) to the closest zoom (last). " +
             "Shown for scrolls whose dnaAnimal is this animal. Empty = the microscope keeps its own default stages.")]
    public List<SpecimenStage> stages = new List<SpecimenStage>();
}

// One microscope zoom step: its image and the label shown on it.
[Serializable]
public class SpecimenStage
{
    public Sprite image;
    [Tooltip("Label on this stage, e.g. הנך קרוב לגלות את רצף ה DNA של הממצא. Empty = no label. Write DNA normally.")]
    [TextArea(1, 3)] public string message;
    [Tooltip("Label at the top-right instead of the bottom-right.")]
    public bool messageAtTop;
}
