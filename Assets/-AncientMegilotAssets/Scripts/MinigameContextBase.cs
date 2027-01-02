using System;
using UnityEngine;

public class MinigameContextBase : MonoBehaviour
{
    [SerializeField] protected RectTransform rect;

    public RectTransform Rect => rect;

    public event Action<Vector2, int> OnQuadrantPressed;

    private void OnEnable()
    {
        if (QuadrantInputRouter.Instance != null)
        {
            QuadrantInputRouter.Instance.RegisterListener(this);
        }
    }

    private void OnDisable()
    {
        if (QuadrantInputRouter.Instance != null)
        {
            QuadrantInputRouter.Instance.UnregisterListener(this);
        }
    }

    public void NotifyQuadrantPressed(Vector2 localPosition, int pointerId)
    {
        OnQuadrantPressed?.Invoke(localPosition, pointerId);
    }
}
