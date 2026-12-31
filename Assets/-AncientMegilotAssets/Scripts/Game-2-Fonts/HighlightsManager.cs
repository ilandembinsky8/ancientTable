using NUnit.Framework;
using System;
using UnityEngine;

public class HighlightsManager : MonoBehaviour
{
    public static event Action<Vector2> OnHighlightPlaced;
    [SerializeField] Highlight highlightPrefab;

    [SerializeField] Vector2[] highlightPositions;

    public void InitHighlights(Vector2[] pos)
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        for (int i = 0; i < pos.Length; i++)
        {
            Instantiate(highlightPrefab, transform).SetTextAndPos(i + 1, pos[i]);
            if (i == 0) OnHighlightPlaced.Invoke(pos[i]);
        }
    }
}
