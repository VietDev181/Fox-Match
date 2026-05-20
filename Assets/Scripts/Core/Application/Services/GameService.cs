using System;

public class GameService : IGameService
{
    public GameStateMachine StateMachine { get; private set; }
    private readonly ScoreUseCase scoreUseCase;
    private readonly ISaveSystem saveSystem;
    private readonly ILivesService livesService;
    private readonly IComboService comboService;
    private readonly EvaluateAnswerUseCase evaluateUseCase;

    public event Action<int> OnScoreChanged;
    public event Action<int> OnLivesChanged;
    public event Action<int, float> OnComboChanged;
    public event Action<int> OnPointsPopup;
    public event Action<int, int> OnGameOver;

    public GameService(
        ScoreUseCase scoreUseCase,
        ISaveSystem saveSystem,
        ILivesService livesService,
        IComboService comboService,
        EvaluateAnswerUseCase evaluateUseCase)
    {
        this.scoreUseCase = scoreUseCase;
        this.saveSystem = saveSystem;
        this.livesService = livesService;
        this.comboService = comboService;
        this.evaluateUseCase = evaluateUseCase;

        this.scoreUseCase.OnScoreChanged += (score) => OnScoreChanged?.Invoke(score);
        this.livesService.OnLivesChanged += (lives) => OnLivesChanged?.Invoke(lives);
        this.comboService.OnComboChanged += (streak, mult) => OnComboChanged?.Invoke(streak, mult);
        this.evaluateUseCase.OnPointsAwarded += (points) => OnPointsPopup?.Invoke(points);
        this.livesService.OnAllLivesLost += GameOver;
    }

    public void SetStateMachine(GameStateMachine machine)
    {
        StateMachine = machine;
    }

    public void AddScore(int value)
    {
        scoreUseCase.AddScore(value);
    }

    public void ResetGame()
    {
        scoreUseCase.Reset();
        livesService.ResetLives();
        comboService.Reset();
    }

    public void GameOver()
    {
        if (StateMachine.CurrentStateType == GameStateType.GameOver) return;
        int current = scoreUseCase.GetCurrentScore();
        int high = scoreUseCase.GetHighScore();
        saveSystem.SaveHighScore(high);
        OnGameOver?.Invoke(current, high);
        StateMachine.ChangeState(GameStateType.GameOver);
    }
}
