using System;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class OptionSelectBase : MonoBehaviour
{
    [Header("Option Select Base")]
    [SerializeField] protected TextMeshProUGUI _optionHeaderText;
    [SerializeField] protected Button _selectButton;
    [Header("Optional")]
    [SerializeField] protected TextMeshProUGUI _buttonText;

    // Raised with this option's id when its Select Button is pressed.
    public event Action<int> OnSelected;

    // Index of this option in its side list. Set by SideScrollHandler when it spawns the option.
    public int Id { get; private set; }

    protected virtual void Awake()
    {
        if (_selectButton != null) _selectButton.onClick.AddListener(Select);
    }

    protected virtual void OnDestroy()
    {
        if (_selectButton != null) _selectButton.onClick.RemoveListener(Select);
    }

    // Override to fill the option's texts from the game's data for this id.
    public virtual void Setup(int id)
    {
        Id = id;
    }

    public void Select()
    {
        OnSelected?.Invoke(Id);
    }

    public virtual void SubscribeToActiveOptionButton(UnityAction action)
    {
        _selectButton.onClick.AddListener(action);
    }
    public virtual void UnSubscribeFromActiveOptionButton(UnityAction action)
    {
        _selectButton.onClick.RemoveListener(action);
    }

}
