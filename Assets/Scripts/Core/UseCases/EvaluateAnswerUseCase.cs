using System;

public class EvaluateAnswerUseCase
{
    private readonly ScoreUseCase scoreUseCase;
    private readonly IComboService combo;
    private readonly ILivesService lives;
    private readonly IDifficultyService difficulty;

    private const int BaseCorrectPoints = 10;

    public event Action<int> OnPointsAwarded;

    public EvaluateAnswerUseCase(
        ScoreUseCase scoreUseCase,
        IComboService combo,
        ILivesService lives,
        IDifficultyService difficulty)
    {
        this.scoreUseCase = scoreUseCase;
        this.combo = combo;
        this.lives = lives;
        this.difficulty = difficulty;
    }

    public bool Evaluate(MathProblem problem, int chosenAnswer)
    {
        bool isCorrect = problem != null && chosenAnswer == problem.CorrectAnswer;

        if (isCorrect)
        {
            combo.Increment();
            float speedFactor = difficulty.RunSpeed / 8f;
            int gained = (int)(BaseCorrectPoints * combo.Multiplier * speedFactor);
            if (gained < BaseCorrectPoints) gained = BaseCorrectPoints;
            scoreUseCase.AddScore(gained);
            OnPointsAwarded?.Invoke(gained);
        }
        else
        {
            combo.Reset();
            lives.LoseLife();
        }

        return isCorrect;
    }
}
