using UnityEngine;

public class Game4Manager : GameManagerBase
{
    [Header("Scanning")]
    [SerializeField] private InfraRedGameManager scanner;
    [SerializeField] private MultispectralScrollCard[] scrollCards;

    //private variables
    private int selectedScrollIndex = -1;

    protected override void Start()
    {
        scanner.RestartGame();
        base.Start();
    }

    protected override void OnEnable()
    {
        for (int i = 0; i < scrollCards.Length; i++)
            scrollCards[i].Bind(scanner.GetScrollData(i));
    }

    protected override void OnDisable()
    {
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

    public void ActivateScan()
    {
        if (selectedScrollIndex < 0)
            return;

        _gameMainPrefab.SetActive(true);
        scanner.RestartGame();
        scanner.SelectScroll(selectedScrollIndex);
        _defaultMainIntroductionContainer.gameObject.SetActive(false);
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
    }

    private void RefreshCardSelection()
    {
        for (int i = 0; i < scrollCards.Length; i++)
            scrollCards[i].SetSelected(i == selectedScrollIndex);
    }
}
