using System;

public interface IMathSessionService
{
    event Action<bool, int> OnAnswerEvaluated;

    MathProblem CreateProblem();
    void SubmitAnswer(MathProblem problem, int answerValue);
}
