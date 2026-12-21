using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Fills a font item on Start from the ScriptTypeSO whose id matches _scriptTypeId.
// Chosen by the wheel (ScrollCenterScaler) when it snaps into the center mark, not by clicking:
// fires On Selected (e.g. FontScrollHandler.CheckScript). The gold center mark sits in front of the list:
// the rows pass below it, and a gold copy of each row (CenterMarkOverlay) shows the part under the mark.
// The name and glyph grow as the row nears the mark (Size by distance); the card itself keeps its size.
public class ScriptTypeButton : MonoBehaviour, ISelectHandler, IDeselectHandler, ICenterDistanceHandler
{
    [SerializeField] UnityEvent<ScriptTypeSO> _onSelected;

    [Header("Highlight")]
    [Tooltip("Hidden on the gold copy.")]
    [SerializeField] Image _background;
    [Tooltip("Gold mark in front of the list. Gets a gold copy of this row.")]
    [SerializeField] CenterMarkOverlay _centerOverlay;

    [Header("Data")]
    [SerializeField] Game2ContentSO _content;
    [Tooltip("id of the script type to show (ScriptTypeSO.id).")]
    [SerializeField] string _scriptTypeId;

    [Header("Texts (optional)")]
    [SerializeField] TextMeshProUGUI _nameText;
    [Tooltip("Shows the script type's sample glyph.")]
    [SerializeField] Image _glyph;
    [Tooltip("Glyph size = sprite pixels x this, so every glyph keeps its own proportions (the Figma exports are @3x).")]
    [SerializeField] float _glyphScale = 0.39f;
    [Tooltip("Largest glyph size. Bigger glyphs shrink to fit, keeping their proportions.")]
    [SerializeField] Vector2 _glyphMaxSize = new Vector2(117f, 28f);

    [Header("Center colors (the gold copy)")]
    [SerializeField] Color _centerTextColor = new Color(0.969f, 0.910f, 0.741f);
    [SerializeField] Color _centerGlyphColor = new Color(0.976f, 0.847f, 0.525f);

    [Header("Size by distance from the mark")]
    [Tooltip("Name scale on the mark / at Far Distance and beyond.")]
    [SerializeField] Vector2 _textScaleNearFar = new Vector2(1.38f, 0.88f);
    [Tooltip("Glyph scale on the mark / at Far Distance and beyond.")]
    [SerializeField] Vector2 _glyphScaleNearFar = new Vector2(1.29f, 0.86f);
    [Tooltip("Distance from the mark, in viewport heights, where the Far scales are reached.")]
    [SerializeField] float _farDistance = 0.49f;
    [Tooltip("The glyph shrinks if it would come closer than this to the name.")]
    [SerializeField] float _minGap = 8f;

    float _distance = -1f;
    bool _isCopy;

    public ScriptTypeSO ScriptType { get; private set; }

    void Start()
    {
        if (_isCopy) return;
        Load(_scriptTypeId);
        if (_centerOverlay != null) _centerOverlay.Register(this);
    }

    void OnDestroy()
    {
        if (!_isCopy && _centerOverlay != null) _centerOverlay.Unregister(this);
    }

    // Turns this object into the gold copy shown inside the center mark.
    public void MakeCenterCopy()
    {
        _isCopy = true;
        if (_background != null) _background.enabled = false;
        if (_nameText != null) _nameText.color = _centerTextColor;
        if (_glyph != null) _glyph.color = _centerGlyphColor;
    }

    // Called on the gold copy each frame: same name, glyph and sizes as its row.
    public void CopyLookFrom(ScriptTypeButton row)
    {
        if (_nameText != null && row._nameText != null)
        {
            if (_nameText.text != row._nameText.text) _nameText.text = row._nameText.text;
            _nameText.rectTransform.localScale = row._nameText.rectTransform.localScale;
        }
        if (_glyph != null && row._glyph != null)
        {
            _glyph.sprite = row._glyph.sprite;
            _glyph.rectTransform.sizeDelta = row._glyph.rectTransform.sizeDelta;
            _glyph.rectTransform.localScale = row._glyph.rectTransform.localScale;
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (ScriptType != null) _onSelected.Invoke(ScriptType);
    }

    public void OnDeselect(BaseEventData eventData) { }

    public void OnCenterDistance(float distance)
    {
        if (Mathf.Abs(distance - _distance) < 0.0005f) return;
        _distance = distance;
        ApplyScale();
    }

    // Name and glyph grow toward the mark, each from its own outer edge (their pivots).
    void ApplyScale()
    {
        if (_distance < 0f) return;
        float u = _farDistance > 0f ? Mathf.Clamp01(_distance / _farDistance) : 1f;
        float textScale = Mathf.Lerp(_textScaleNearFar.x, _textScaleNearFar.y, u);
        float glyphScale = Mathf.Lerp(_glyphScaleNearFar.x, _glyphScaleNearFar.y, u);

        float textWidth = 0f;
        if (_nameText != null)
        {
            RectTransform t = _nameText.rectTransform;
            t.localScale = Vector3.one * textScale;
            textWidth = _nameText.preferredWidth * textScale - t.anchoredPosition.x; // the text itself, incl. its right padding
        }

        if (_glyph != null)
        {
            RectTransform g = _glyph.rectTransform;
            float room = ((RectTransform)transform).rect.width - g.anchoredPosition.x - textWidth - _minGap;
            if (g.rect.width > 0f) glyphScale = Mathf.Min(glyphScale, room / g.rect.width);
            g.localScale = Vector3.one * Mathf.Max(0f, glyphScale);
        }
    }

    // Sprite pixels x scale, shrunk to fit the max size. Keeps the sprite's proportions.
    void SizeGlyph()
    {
        if (_glyph == null || _glyph.sprite == null) return;
        Vector2 size = _glyph.sprite.rect.size * _glyphScale;
        size *= Mathf.Min(1f, _glyphMaxSize.x / size.x, _glyphMaxSize.y / size.y);
        _glyph.rectTransform.sizeDelta = size;
        ApplyScale();
    }

    // Can also be called right after Instantiate to give a spawned button its id.
    public void Load(string scriptTypeId)
    {
        _scriptTypeId = scriptTypeId;
        ScriptType = _content != null ? _content.GetScriptType(scriptTypeId) : null;

        if (ScriptType == null)
        {
            Debug.LogWarning($"[{nameof(ScriptTypeButton)}] No script type with id '{scriptTypeId}' on '{name}'.", this);
            return;
        }

        if (_nameText != null) _nameText.text = ScriptType.displayName;

        if (_glyph != null)
        {
            _glyph.sprite = ScriptType.sampleGlyph;
            SizeGlyph();
        }
    }
}
