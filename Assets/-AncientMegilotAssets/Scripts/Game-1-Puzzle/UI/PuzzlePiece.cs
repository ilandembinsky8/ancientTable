using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine;

// One draggable scroll piece. Created and set up by PuzzleBoard.
// When dropped close enough to its spot it moves into the board and locks there.
public class PuzzlePiece : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, ICanvasRaycastFilter
{
    const float ALPHA_THRESHOLD = 0.1f;

    [SerializeField] RectTransform _rect;
    [SerializeField] RawImage _image;

    PuzzleBoard _board;
    RectTransform _dragLayer;
    Vector3 _grabOffset;
    Vector3 _startPosition;

    public string PieceId { get; private set; }
    // Spot inside the board content (local position).
    public Vector3 Target { get; private set; }
    public float TargetRotation { get; private set; }
    public bool IsPlaced { get; private set; }
    public RectTransform Rect => _rect;

    private bool _isDragging;

    public void Setup(PuzzleBoard board, RectTransform dragLayer, string pieceId, Sprite sprite, float scale,
                      Vector3 start, float startRotation, Vector3 target, float targetRotation)
    {
        _board = board;
        _dragLayer = dragLayer;
        PieceId = pieceId;

        // Show only this sprite's area of its texture, which may be a shared atlas.
        Texture2D fullTexture = sprite.texture;
        // Unity trims empty edges off textureRect, so step back to the full sprite area. Otherwise
        // the trimmed picture is stretched to the full size and the pieces don't meet.
        Rect spriteArea = new Rect(sprite.textureRect.position - sprite.textureRectOffset, sprite.rect.size);
        _image.texture = fullTexture;
        _image.uvRect = new Rect(
            spriteArea.x / fullTexture.width,
            spriteArea.y / fullTexture.height,
            spriteArea.width / fullTexture.width,
            spriteArea.height / fullTexture.height);

        _rect.anchorMin = _rect.anchorMax = _rect.pivot = new Vector2(0.5f, 0.5f);
        _rect.sizeDelta = sprite.rect.size * scale; // scale 1 = 1:1, like the Figma
        _startPosition = start;
        _rect.localPosition = _startPosition;
        _rect.localEulerAngles = new Vector3(0f, 0f, startRotation);
        Target = target;
        TargetRotation = targetRotation;
        IsPlaced = false;
        _image.raycastTarget = true;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = false;
        if (IsPlaced) return;
        if (!IsPixelNonTransparent(_image, eventData.pressPosition, eventData.pressEventCamera)) return; // only start drag if the pixel under the pointer is not fully transparent

        _isDragging = true;
        _rect.SetAsLastSibling(); // draw above the other loose pieces
        if (ToLayer(eventData, out Vector2 pointerPosition))
        { _grabOffset = _rect.localPosition - (Vector3)pointerPosition; }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging || IsPlaced) return;
        if (ToLayer(eventData, out Vector2 pointerPosition))
        { _rect.localPosition = (Vector3)pointerPosition + _grabOffset; }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDragging || IsPlaced) return;

        _isDragging = false;
        bool wasPlacedOnBoard = _board.TryPlace(this);
        // Hard-coded blocker for pieces dragged off screen.
        bool isOutsideAllowedArea =
            _rect.localPosition.x > -150f || _rect.localPosition.x < -800f ||
            _rect.localPosition.y < -450f || _rect.localPosition.y > 450f;

        if (!wasPlacedOnBoard && isOutsideAllowedArea)
        { _rect.localPosition = _startPosition; }
    }

    // Moves into the board content at its spot and stops reacting to drags.
    public void Lock(RectTransform boardContent)
    {
        IsPlaced = true;
        _rect.SetParent(boardContent, false);
        _rect.localPosition = Target;
        _rect.localEulerAngles = new Vector3(0f, 0f, TargetRotation);
        _image.raycastTarget = false;
    }

    private bool ToLayer(PointerEventData eventData, out Vector2 local)
    {
        return RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _dragLayer, eventData.position, eventData.pressEventCamera, out local);
    }

    // Unity calls this on every click. Returning false lets the click pass through
    // transparent pixels to the pieces underneath.
    public bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
    {
        if (IsPlaced) return false;
        return IsPixelNonTransparent(_image, screenPoint, eventCamera);
    }

    /// <summary>
    /// Checks whether the Image under a screen position is visible enough to count as a hit.
    /// </summary>
    /// <param name="rawImage">The RawImage to sample.</param>
    /// <param name="screenPosition">The screen position to check.</param>
    /// <returns>True if the pixel is not fully transparent, false otherwise.</returns>
    private bool IsPixelNonTransparent(RawImage rawImage, Vector2 screenPosition, Camera eventCamera)
    {
        Texture2D pieceTexture = rawImage.texture as Texture2D;
        if (pieceTexture == null) return false;

        RectTransform imageRect = rawImage.rectTransform;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(imageRect, screenPosition, eventCamera, out Vector2 localPoint))
        { return false; }

        // Local point -> 0..1 across the rect.
        Rect localBounds = imageRect.rect;
        float normalizedX = (localPoint.x - localBounds.xMin) / localBounds.width;
        float normalizedY = (localPoint.y - localBounds.yMin) / localBounds.height;

        // 0..1 across the rect -> 0..1 across the texture, respecting the UV rect.
        Rect uvRect = rawImage.uvRect;
        float textureU = uvRect.x + normalizedX * uvRect.width;
        float textureV = uvRect.y + normalizedY * uvRect.height;

        // 0..1 across the texture -> pixel coordinates.
        int pixelX = Mathf.FloorToInt(textureU * pieceTexture.width);
        int pixelY = Mathf.FloorToInt(textureV * pieceTexture.height);

        if (pixelX < 0 || pixelY < 0 || pixelX >= pieceTexture.width || pixelY >= pieceTexture.height)
        {
            return false;
        }

        return pieceTexture.GetPixel(pixelX, pixelY).a > ALPHA_THRESHOLD;
    }

}