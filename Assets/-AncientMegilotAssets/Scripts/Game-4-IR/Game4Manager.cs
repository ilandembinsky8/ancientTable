using UnityEngine;
using System;
using System.Collections;

public class Game4Manager : GameManagerBase
{
    [Header("Scanning")]
    [SerializeField] private InfraRedGameManager scanner;
    [SerializeField] private MultispectralScrollCard[] scrollCards = new MultispectralScrollCard[0];


    //private variables
    private int selectedScrollIndex = -1;

    private Coroutine bindCardsRoutine;

    protected override void Start()
    {
        scanner.RestartGame();
        base.Start();
    }

    protected override void OnEnable()
    {
        _sideListContainer.OnAnySideOptionSelected += SelectScroll;
        bindCardsRoutine = StartCoroutine(BindSidebarCards());
    }

    protected override void OnDisable()
    {
        _sideListContainer.OnAnySideOptionSelected -= SelectScroll;

        if (bindCardsRoutine != null)
        {
            StopCoroutine(bindCardsRoutine);
            bindCardsRoutine = null;
        }
    }

    public void SelectScroll(int index)
    {
        if (index < 0 || index >= scrollCards.Length ||
            scanner.GetScrollData(index) == null)
            return;

        selectedScrollIndex = index;
        RefreshCardSelection();
        _defaultMainIntroductionContainer.OnOptionSelected();
    }

    private void SetSidebarInteractable(bool interactable)
    {
        foreach (MultispectralScrollCard card in scrollCards)
            card.SetInteractable(interactable);
    }

    public void ActivateScan()
    {
        if (selectedScrollIndex < 0)
            return;

        _gameMainPrefab.SetActive(true);
        scanner.RestartGame();
        scanner.SelectScroll(selectedScrollIndex);
        _defaultMainIntroductionContainer.gameObject.SetActive(false);

        _defaultMainIntroductionContainer.gameObject.SetActive(false);
        SetSidebarInteractable(false);
    }

    public void ReturnToSelection()
    {
        OnGameEnded();
    }

    protected override void OnGameEnded()
    {
        selectedScrollIndex = -1;
        scanner.RestartGame();
        base.OnGameEnded();

        RefreshCardSelection();
        SetSidebarInteractable(true);
    }

    private IEnumerator BindSidebarCards()
    {
        yield return null;

        scrollCards = _sideListContainer.GetComponentsInChildren<MultispectralScrollCard>(true);

        foreach (MultispectralScrollCard card in scrollCards)
            card.Bind(scanner.GetScrollData(card.Id));

        RefreshCardSelection();
        bindCardsRoutine = null;
    }

    private void RefreshCardSelection()
    {
        foreach (MultispectralScrollCard card in scrollCards)
            card.SetSelected(card.Id == selectedScrollIndex);
    }
}
