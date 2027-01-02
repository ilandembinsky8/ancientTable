using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class QuadrantInputRouter : MonoBehaviour
{
    public static QuadrantInputRouter Instance { get; private set; }

    private readonly List<MinigameContextBase> _listeningMinigames = new List<MinigameContextBase>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void RegisterListener(MinigameContextBase minigame)
    {
        if (!_listeningMinigames.Contains(minigame))
            _listeningMinigames.Add(minigame);
    }

    public void UnregisterListener(MinigameContextBase minigame)
    {
        _listeningMinigames.Remove(minigame);
    }

    private void Update()
    {
        if (Touchscreen.current != null)
        {
            foreach (var touch in Touchscreen.current.touches)
            {
                if (touch.press.wasPressedThisFrame)
                {
                    RoutePressToQuadrant(touch.position.ReadValue(), touch.touchId.ReadValue());
                }
            }
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Touchscreen.current == null || Touchscreen.current.touches.Count == 0)
            {
                RoutePressToQuadrant(Mouse.current.position.ReadValue(), -1);
            }
        }
    }

    private void RoutePressToQuadrant(Vector2 screenPosition, int pointerId)
    {
        for (int i = 0; i < _listeningMinigames.Count; i++)
        {
            MinigameContextBase minigame = _listeningMinigames[i];
            if (minigame == null || !minigame.isActiveAndEnabled) continue;

            RectTransform quadrantRect = minigame.GetComponent<RectTransform>();

            if (RectTransformUtility.RectangleContainsScreenPoint(quadrantRect, screenPosition))
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    quadrantRect,
                    screenPosition,
                    null,
                    out Vector2 localPoint);

                minigame.NotifyQuadrantPressed(localPoint, pointerId);
                break;
            }
        }
    }
}
