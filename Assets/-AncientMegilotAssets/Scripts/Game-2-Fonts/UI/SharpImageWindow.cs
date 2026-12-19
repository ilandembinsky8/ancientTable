using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class SharpImageWindow : MonoBehaviour
{
    [SerializeField] LockToTargetRect sharpImageRect;
    [SerializeField] Image sharpImageImage;

    private RectTransform _rect;

    public void Setup(Vector4 posAndSize, RectTransform blurImageTransform, Sprite sprite)
    {
        SetPosAndSize(posAndSize);
        sharpImageImage.sprite = sprite;
        sharpImageRect.SetLockTarget(blurImageTransform);
    }

    public void SetPosAndSize(Vector4 posAndSize)
    {
        if (_rect == null) _rect = GetComponent<RectTransform>();

        _rect.anchoredPosition = new(posAndSize.x, -posAndSize.y);
        _rect.sizeDelta = new(posAndSize.z, posAndSize.w);
    }

}
