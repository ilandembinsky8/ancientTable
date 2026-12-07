using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Fills a font item on Start from the ScriptTypeSO whose id matches _scriptTypeId.
// Chosen by the wheel (ScrollCenterScaler) when it snaps into the center mark, not by clicking:
// fires On Selected (e.g. FontScrollHandler.CheckScript). While over the mark it hides its own
// background, so the fixed gold mark behind the list shows through.
public class ScriptTypeButton : MonoBehaviour, ISelectHandler, IDeselectHandler, ICenterMarkHandler
{
    [SerializeField] UnityEvent<ScriptTypeSO> _onSelected;

    [Header("Highlight")]
    [Tooltip("Hidden while the item is over the center mark.")]
    [SerializeField] Image _background;

    [Header("Data")]
    [SerializeField] Game2ContentSO _content;
    [Tooltip("id of the script type to show (ScriptTypeSO.id).")]
    [SerializeField] string _scriptTypeId;

    [Header("Texts (optional)")]
    [SerializeField] TextMeshProUGUI _nameText;
    [Tooltip("Shows the script type's sample glyph.")]
    [SerializeField] Image _glyph;

    public ScriptTypeSO ScriptType { get; private set; }

    void Start()
    {
        Load(_scriptTypeId);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (ScriptType != null) _onSelected.Invoke(ScriptType);
    }

    public void OnDeselect(BaseEventData eventData) { }

    public void OnCenterMarkEnter()
    {
        if (_background != null) _background.enabled = false;
    }

    public void OnCenterMarkExit()
    {
        if (_background != null) _background.enabled = true;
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
        }
    }
}
