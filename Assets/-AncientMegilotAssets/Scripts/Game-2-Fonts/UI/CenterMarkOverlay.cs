using System.Collections.Generic;
using UnityEngine;

// Goes on an object inside the gold center mark (with a RectMask2D sized like the mark's fill).
// The mark sits in front of the scrolling list, so the black rows pass below it. Each row registers
// here and gets a gold copy that follows it, clipped to the mark: the part of a row under the mark
// shows gold, the rest stays as the row itself.
[DefaultExecutionOrder(100)]
public class CenterMarkOverlay : MonoBehaviour
{
    [Tooltip("Where the gold copies go. Empty = this object.")]
    [SerializeField] RectTransform _copiesParent;

    readonly List<ScriptTypeButton> _rows = new List<ScriptTypeButton>();
    readonly List<ScriptTypeButton> _copies = new List<ScriptTypeButton>();

    RectTransform Parent { get { return _copiesParent != null ? _copiesParent : (RectTransform)transform; } }

    public void Register(ScriptTypeButton row)
    {
        if (_rows.Contains(row)) return;
        ScriptTypeButton copy = Instantiate(row, Parent);
        copy.MakeCenterCopy();
        copy.name = row.name + " (Gold)";

        RectTransform from = (RectTransform)row.transform;
        RectTransform to = (RectTransform)copy.transform;
        to.anchorMin = to.anchorMax = new Vector2(0.5f, 0.5f);
        to.pivot = from.pivot;
        to.sizeDelta = from.rect.size;

        _rows.Add(row);
        _copies.Add(copy);
    }

    public void Unregister(ScriptTypeButton row)
    {
        int i = _rows.IndexOf(row);
        if (i < 0) return;
        if (_copies[i] != null) Destroy(_copies[i].gameObject);
        _rows.RemoveAt(i);
        _copies.RemoveAt(i);
    }

    void LateUpdate()
    {
        Vector3 parentScale = Parent.lossyScale;
        for (int i = 0; i < _rows.Count; i++)
        {
            ScriptTypeButton row = _rows[i];
            ScriptTypeButton copy = _copies[i];
            if (row == null || copy == null) continue;

            bool active = row.gameObject.activeInHierarchy;
            if (copy.gameObject.activeSelf != active) copy.gameObject.SetActive(active);
            if (!active) continue;

            RectTransform from = (RectTransform)row.transform;
            RectTransform to = (RectTransform)copy.transform;
            to.sizeDelta = from.rect.size;
            to.position = from.position;
            Vector3 s = from.lossyScale;
            to.localScale = new Vector3(s.x / parentScale.x, s.y / parentScale.y, 1f);
            copy.CopyLookFrom(row);
        }
    }
}
