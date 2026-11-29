using UnityEngine;

public class Game4Manager : GameManagerBase
{
    [Header("Scanning")]
    [SerializeField] private InfraRedGameManager scanner;

    protected override void Start()
    {
        scanner.RestartGame();
        base.Start();
    }

    protected override void OnEnable()
    {
    }

    protected override void OnDisable()
    {
    }
    public void SelectScroll(int index)
    {
        //activate the game main prefab to initialize the scanner and its controls
        _gameMainPrefab.SetActive(true);

        scanner.RestartGame();
        scanner.SelectScroll(index);

        _isGameVariationSelected = true;
        _defaultMainIntroductionContainer.gameObject.SetActive(false);
    }

    public void ReturnToSelection()
    {
        OnGameEnded();
    }

    protected override void OnGameEnded()
    {
        scanner.RestartGame();
        base.OnGameEnded();
    }
}
