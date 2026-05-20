using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIGame : MonoBehaviour
{
    private IAudioService _audio;
    private ISceneService _sceneService;

    public Button homeButton;
    public Button pauseButton;
    public Button settingButton;
    public Button resumeButton;
    public Button resumeSettingButton;
    public Button replayButton;
    public Button replayGameOverButton;

    [Header("UI Texts")]
    [SerializeField] private TextMeshProUGUI gameOverScoreText;
    [SerializeField] private TextMeshProUGUI gameOverHighScoreText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI comboText;
    [SerializeField] private TextMeshProUGUI pointsPopupPrefabText;

    [Header("Lives")]
    [SerializeField] private Image[] lifeIcons;

    [Header("UI Panel")]
    public GameObject pausePanel;
    public GameObject setttingPanel;
    public GameObject gameOverPanel;

    public event Action OnPauseRequested;
    public event Action OnResumeRequested;

    public void Initialize(IAudioService audio, ISceneService sceneService)
    {
        _audio = audio;
        _sceneService = sceneService;

        homeButton.onClick.AddListener(OnHomeGame);
        pauseButton.onClick.AddListener(OnPauseGame);
        settingButton.onClick.AddListener(OnSettingGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        resumeSettingButton.onClick.AddListener(OnResumeGame);
        replayButton.onClick.AddListener(OnReplayGame);
        replayGameOverButton.onClick.AddListener(OnReplayGame);

        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        if (comboText != null) comboText.text = string.Empty;
    }

    private void OnHomeGame()
    {
        _audio.PlayClickSFX();
        _sceneService.LoadStartScene();
    }

    private void OnPauseGame()
    {
        _audio.PlayClickSFX();
        pausePanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private void OnSettingGame()
    {
        _audio.PlayClickSFX();
        setttingPanel.SetActive(true);
        OnPauseRequested?.Invoke();
    }

    private void OnResumeGame()
    {
        _audio.PlayClickSFX();
        pausePanel.SetActive(false);
        setttingPanel.SetActive(false);
        OnResumeRequested?.Invoke();
    }

    private void OnReplayGame()
    {
        _audio.PlayClickSFX();
        _audio.PlayGameBGM();
        _sceneService.ReloadCurrentScene();
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null) scoreText.text = score.ToString();
    }

    public void UpdateLives(int current)
    {
        if (lifeIcons == null) return;
        for (int i = 0; i < lifeIcons.Length; i++)
            if (lifeIcons[i] != null) lifeIcons[i].enabled = i < current;
    }

    public void UpdateCombo(int streak, float multiplier)
    {
        if (comboText == null) return;
        comboText.text = streak >= 2 ? $"x{multiplier:0.##}  Combo {streak}" : string.Empty;
    }

    public void ShowPointsPopup(int points)
    {
        if (pointsPopupPrefabText == null) return;
        var popup = Instantiate(pointsPopupPrefabText, pointsPopupPrefabText.transform.parent);
        popup.text = "+" + points;
        popup.gameObject.SetActive(true);
        Destroy(popup.gameObject, 1.2f);
    }

    public void ShowGameOver(int currentScore, int highScore)
    {
        _audio.PlayGameOverBGM();
        gameOverPanel.SetActive(true);
        OnPauseRequested?.Invoke();

        gameOverScoreText.text = "Score: " + currentScore;
        gameOverHighScoreText.text = "Best Score\n" + highScore;
    }
}
