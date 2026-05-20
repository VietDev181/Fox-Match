using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private UIGame uiGame;

    private IGameService gameService;
    private IAudioService audioService;
    private IDifficultyService difficultyService;

    public void Initialize(IGameService service, IAudioService audio, IDifficultyService difficulty)
    {
        gameService = service;
        audioService = audio;
        difficultyService = difficulty;

        gameService.OnScoreChanged += uiGame.UpdateScore;
        gameService.OnLivesChanged += uiGame.UpdateLives;
        gameService.OnComboChanged += uiGame.UpdateCombo;
        gameService.OnPointsPopup += uiGame.ShowPointsPopup;
        gameService.OnGameOver += HandleGameOver;
    }

    private void Start()
    {
        audioService.PlayGameBGM();
    }

    private void Update()
    {
        if (gameService == null) return;
        if (gameService.StateMachine.CurrentStateType != GameStateType.Playing) return;

        gameService.StateMachine.Update();
        difficultyService.Tick(Time.deltaTime);
    }

    private void HandleGameOver(int current, int high)
    {
        uiGame.ShowGameOver(current, high);
    }

    private void OnDestroy()
    {
        if (gameService == null) return;
        gameService.OnScoreChanged -= uiGame.UpdateScore;
        gameService.OnLivesChanged -= uiGame.UpdateLives;
        gameService.OnComboChanged -= uiGame.UpdateCombo;
        gameService.OnPointsPopup -= uiGame.ShowPointsPopup;
        gameService.OnGameOver -= HandleGameOver;
    }
}
