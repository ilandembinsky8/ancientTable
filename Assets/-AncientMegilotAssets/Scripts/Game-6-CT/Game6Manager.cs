using System.Collections;
using UnityEngine;

public class Game6Manager : GameManagerBase
{
    [SerializeField] private CTGameController scanner;

    private Coroutine _bindCardsRoutine;

    protected override void OnEnable()
    {
        base.OnEnable();
        _bindCardsRoutine = StartCoroutine(BindSidebarCards());
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        if (_bindCardsRoutine != null)
        {
            StopCoroutine(_bindCardsRoutine);
            _bindCardsRoutine = null;
        }
    }

    protected override void OnAnyLevelOptionSelected(int id)
    {
        if (!scanner.TrySelectSpecimen(id))
            return;

        // Restore the introduction if the player changes specimens mid-scan.
        base.OnGameEnded();
        base.OnAnyLevelOptionSelected(id);
    }

    protected override void TryStartGame()
    {
        if (!_isGameVariationSelected || !scanner.CanStartScan)
            return;

        base.TryStartGame();
        scanner.StartScan();
    }

    protected override void OnGameEnded()
    {
        scanner.ResetToSelection();
        base.OnGameEnded();
    }

    public void ReturnToSelection()
    {
        OnGameEnded();
    }

    private IEnumerator BindSidebarCards()
    {
        yield return null;

        CTOptionSelect[] cards =
            _sideListContainer.GetComponentsInChildren<CTOptionSelect>(true);

        scanner.BindSidebarCards(cards);
        _bindCardsRoutine = null;
    }
}