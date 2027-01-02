using UnityEngine;

public class Game2Context : MinigameContextBase
{
    [SerializeField] private WordingManager wordingManager;
    [SerializeField] private HighlightsManager highlightsManager;

    public WordingManager WordingManager => wordingManager;
    public HighlightsManager HighlightsManager => highlightsManager;
}
