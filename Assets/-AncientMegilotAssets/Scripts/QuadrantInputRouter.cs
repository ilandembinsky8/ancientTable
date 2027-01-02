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
            Camera quadrantCamera = GetCanvasCamera(quadrantRect);

            // Each camera draws only its own part of the screen, so ignore presses outside it.
            if (quadrantCamera != null && !quadrantCamera.pixelRect.Contains(screenPosition)) continue;

            if (RectTransformUtility.RectangleContainsScreenPoint(quadrantRect, screenPosition, quadrantCamera))
            {
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    quadrantRect,
                    screenPosition,
                    quadrantCamera,
                    out Vector2 localPoint);

                minigame.NotifyQuadrantPressed(localPoint, pointerId);
                break;
            }
        }
    }

    // The camera that draws this object's canvas, or null for a Screen Space - Overlay canvas.
    private static Camera GetCanvasCamera(RectTransform target)
    {
        Canvas canvas = target.GetComponentInParent<Canvas>();
        if (canvas == null) return null;

        canvas = canvas.rootCanvas;
        return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
    }
}
