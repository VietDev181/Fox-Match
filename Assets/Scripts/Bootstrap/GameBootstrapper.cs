using UnityEngine;
using System.Collections.Generic;

public class GameBootstrapper : MonoBehaviour
{
    [Header("Infrastructure")]
    [SerializeField] private AudioService audioServiceMono;
    [SerializeField] private SceneService sceneServiceMono;

    [Header("Presentation")]
    [SerializeField] private GameController gameController;
    [SerializeField] private UIGame uiGame;
    [SerializeField] private UISetting uiSetting;

    [Header("Gameplay")]
    [SerializeField] private LaneSystem laneSystem;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private GateSpawner gateSpawner;
    [SerializeField] private MathProblemUI mathProblemUI;
    [SerializeField] private FXController fxController;

    [Header("Tuning")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private float baseSpeed = 8f;
    [SerializeField] private float maxSpeed = 22f;
    [SerializeField] private float speedGrowth = 0.15f;
    [SerializeField] private float baseSpacing = 22f;
    [SerializeField] private float minSpacing = 11f;
    [SerializeField] private float spacingShrink = 0.07f;

    private void Awake()
    {
        IAudioService audio = audioServiceMono;
        ISceneService sceneService = sceneServiceMono;
        ISaveSystem saveSystem = new SaveSystem();

        ScoreModel scoreModel = new ScoreModel(saveSystem.LoadHighScore());
        ScoreUseCase scoreUseCase = new ScoreUseCase(scoreModel);

        ILivesService livesService = new LivesService(maxLives);
        IComboService comboService = new ComboService();

        DifficultyModel difficultyModel = new DifficultyModel(
            baseSpeed, maxSpeed, speedGrowth,
            baseSpacing, minSpacing, spacingShrink);
        IDifficultyService difficultyService = new DifficultyService(difficultyModel);

        EvaluateAnswerUseCase evaluateUseCase = new EvaluateAnswerUseCase(
            scoreUseCase, comboService, livesService, difficultyService);

        IMathProblemGenerator generator = new MathProblemGenerator();
        IMathSessionService session = new MathSessionService(generator, difficultyService, evaluateUseCase);

        GameService gameService = new GameService(scoreUseCase, saveSystem, livesService, comboService, evaluateUseCase);

        var states = new Dictionary<GameStateType, IGameState>
        {
            { GameStateType.Playing,  new PlayingState(gameService, difficultyService) },
            { GameStateType.Paused,   new PausedState() },
            { GameStateType.GameOver, new GameOverState() }
        };
        GameStateMachine stateMachine = new GameStateMachine(states);
        gameService.SetStateMachine(stateMachine);

        gameController.Initialize(gameService, audio, difficultyService);
        uiGame.Initialize(audio, sceneService);
        uiSetting.Initialize(audio);

        playerController.Initialize(difficultyService, gameService);
        gateSpawner.Initialize(session, difficultyService);
        mathProblemUI.Initialize(gateSpawner);
        if (fxController != null) fxController.Initialize(session);

        uiGame.OnPauseRequested += () =>
        {
            Time.timeScale = 0f;
            if (stateMachine.CurrentStateType == GameStateType.Playing)
                stateMachine.ChangeState(GameStateType.Paused);
        };
        uiGame.OnResumeRequested += () =>
        {
            Time.timeScale = 1f;
            if (stateMachine.CurrentStateType == GameStateType.Paused)
                stateMachine.ChangeState(GameStateType.Playing);
        };

        stateMachine.ChangeState(GameStateType.Playing);
        uiGame.UpdateLives(livesService.Current);
    }
}
