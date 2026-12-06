using System.Collections;
using UnityEngine;

public class Game6Manager : GameManagerBase
{
    [SerializeField] private CTGameController scanner;

    private Coroutine _bindCardsRoutine;

    protected override void Start()
    {
        //we do override here but not call the base.Start() because it will hides the object assigned to Game Main Prefab - which we do not want
    }

    protected override void OnEnable()
    {
        _sideListContainer.OnAnySideOptionSelected += scanner.SelectSpecimen;
        _bindCardsRoutine = StartCoroutine(BindSidebarCards());
    }

    protected override void OnDisable()
    {
        _sideListContainer.OnAnySideOptionSelected -= scanner.SelectSpecimen;

        if (_bindCardsRoutine != null)
        {
            StopCoroutine(_bindCardsRoutine);
            _bindCardsRoutine = null;
        }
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