using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class LockToTargetRect : MonoBehaviour
{
    private RectTransform targetImage;
    private RectTransform _rect;

    [ContextMenu("Sync Now")]
    public void Sync()
    {
        if (targetImage == null) return;
        if (_rect == null) _rect = GetComponent<RectTransform>();

        _rect.position = targetImage.position;
        _rect.sizeDelta = targetImage.rect.size;
        _rect.rotation = targetImage.rotation;
        _rect.localScale = targetImage.localScale;
    }

    public void SetLockTarget(RectTransform targetRect)
    {
        targetImage = targetRect;
        Sync();
    }

#if UNITY_EDITOR
    private void OnValidate() => Sync();
#endif
}
