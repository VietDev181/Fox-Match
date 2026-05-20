using System;

public class MathSessionService : IMathSessionService
{
    private readonly IMathProblemGenerator generator;
    private readonly IDifficultyService difficulty;
    private readonly EvaluateAnswerUseCase evaluator;

    public event Action<bool, int> OnAnswerEvaluated;

    public MathSessionService(
        IMathProblemGenerator generator,
        IDifficultyService difficulty,
        EvaluateAnswerUseCase evaluator)
    {
        this.generator = generator;
        this.difficulty = difficulty;
        this.evaluator = evaluator;
    }

    public MathProblem CreateProblem()
    {
        return generator.Generate(difficulty.Tier);
    }

    public void SubmitAnswer(MathProblem problem, int answerValue)
    {
        if (problem == null) return;
        bool correct = evaluator.Evaluate(problem, answerValue);
        OnAnswerEvaluated?.Invoke(correct, answerValue);
    }
}
