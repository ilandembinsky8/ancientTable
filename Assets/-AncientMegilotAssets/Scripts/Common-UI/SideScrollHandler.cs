using System.Collections.Generic;
using UnityEngine;
using System;

// Spawns the side-list options from a prefab and reports which one was selected, by id (its index).
public class SideScrollHandler : MonoBehaviour
{
    [Tooltip("The game's option card prefab (an OptionSelectBase or a subclass).")]
    [SerializeField] private OptionSelectBase _optionPrefab;
    [Tooltip("How many options to spawn. Ids are 0 .. count-1.")]
    [SerializeField] private int _optionCount;

    public Action<int> OnAnySideOptionSelected;
    private readonly List<OptionSelectBase> _optionButtons = new List<OptionSelectBase>();

    private void Start()
    {
        SpawnOptions();
    }

    private void OnDestroy()
    {
        foreach (OptionSelectBase optionButton in _optionButtons)
            if (optionButton != null) optionButton.OnSelected -= OnAnyOptionButtonPressed;
        _optionButtons.Clear();
    }

    public void SpawnOptions()
    {
        if (_optionPrefab == null) { Debug.LogWarning("SideScrollHandler: no option prefab assigned.", this); return; }

        // Remove the design-time placeholder cards.
        for (int i = transform.childCount - 1; i >= 0; i--)
            Destroy(transform.GetChild(i).gameObject);

        for (int id = 0; id < _optionCount; id++)
        {
            OptionSelectBase option = Instantiate(_optionPrefab, transform);
            option.Setup(id);
            option.OnSelected += OnAnyOptionButtonPressed;
            _optionButtons.Add(option);
        }
        Debug.Log($"<color=yellow>SideScrollHandler: Spawned {_optionButtons.Count} options</color>");
    }

    private void OnAnyOptionButtonPressed(int id) { OnAnySideOptionSelected?.Invoke(id); }

}
