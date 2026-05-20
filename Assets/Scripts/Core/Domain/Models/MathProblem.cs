public class MathProblem
{
    public string Expression { get; }
    public int CorrectAnswer { get; }
    public int[] Options { get; }
    public int CorrectIndex { get; }

    public MathProblem(string expression, int correctAnswer, int[] options, int correctIndex)
    {
        Expression = expression;
        CorrectAnswer = correctAnswer;
        Options = options;
        CorrectIndex = correctIndex;
    }
}
