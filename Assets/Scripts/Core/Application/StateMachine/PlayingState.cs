public class PlayingState : IGameState
{
    private readonly GameService gameService;
    private readonly IDifficultyService difficulty;

    public PlayingState(GameService service, IDifficultyService difficulty)
    {
        gameService = service;
        this.difficulty = difficulty;
    }

    public void Enter()
    {
        difficulty.ResetDifficulty();
        gameService.ResetGame();
    }

    public void Exit() { }
    public void Update() { }
}
