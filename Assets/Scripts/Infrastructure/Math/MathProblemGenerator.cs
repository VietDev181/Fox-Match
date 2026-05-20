using System;
using System.Collections.Generic;

public class MathProblemGenerator : IMathProblemGenerator
{
    private readonly Random rng;

    public MathProblemGenerator(int? seed = null)
    {
        rng = seed.HasValue ? new Random(seed.Value) : new Random();
    }

    public MathProblem Generate(int tier)
    {
        string expression;
        int answer;

        switch (tier)
        {
            case 0: BuildAddSub(1, 10, out expression, out answer); break;
            case 1: BuildAddSub(1, 25, out expression, out answer); break;
            case 2: BuildMixedSimple(out expression, out answer); break;
            case 3: BuildMixedHard(out expression, out answer); break;
            default: BuildMultiStep(out expression, out answer); break;
        }

        int[] options = BuildOptions(answer, tier, out int correctIndex);
        return new MathProblem(expression, answer, options, correctIndex);
    }

    private void BuildAddSub(int min, int max, out string expression, out int answer)
    {
        int a = rng.Next(min, max + 1);
        int b = rng.Next(min, max + 1);
        if (rng.Next(2) == 0)
        {
            answer = a + b;
            expression = $"{a} + {b}";
        }
        else
        {
            if (b > a) (a, b) = (b, a);
            answer = a - b;
            expression = $"{a} - {b}";
        }
    }

    private void BuildMixedSimple(out string expression, out int answer)
    {
        int op = rng.Next(3);
        if (op == 0) { BuildAddSub(1, 25, out expression, out answer); return; }
        if (op == 1)
        {
            int a = rng.Next(2, 6);
            int b = rng.Next(2, 6);
            answer = a * b;
            expression = $"{a} × {b}";
            return;
        }
        int divisor = rng.Next(2, 6);
        int quotient = rng.Next(2, 6);
        int dividend = divisor * quotient;
        answer = quotient;
        expression = $"{dividend} ÷ {divisor}";
    }

    private void BuildMixedHard(out string expression, out int answer)
    {
        int op = rng.Next(4);
        if (op == 0) { BuildAddSub(5, 50, out expression, out answer); return; }
        if (op == 1)
        {
            int a = rng.Next(3, 10);
            int b = rng.Next(3, 10);
            answer = a * b;
            expression = $"{a} × {b}";
            return;
        }
        if (op == 2)
        {
            int divisor = rng.Next(2, 10);
            int quotient = rng.Next(2, 10);
            int dividend = divisor * quotient;
            answer = quotient;
            expression = $"{dividend} ÷ {divisor}";
            return;
        }
        int x = rng.Next(2, 12);
        int y = rng.Next(2, 12);
        answer = x * y;
        expression = $"{x} × {y}";
    }

    private void BuildMultiStep(out string expression, out int answer)
    {
        int a = rng.Next(2, 12);
        int b = rng.Next(2, 12);
        int c = rng.Next(1, 20);
        int mode = rng.Next(3);
        if (mode == 0)
        {
            answer = a * b + c;
            expression = $"{a} × {b} + {c}";
        }
        else if (mode == 1)
        {
            answer = a * b - c;
            expression = $"{a} × {b} - {c}";
        }
        else
        {
            int divisor = rng.Next(2, 8);
            int quotient = rng.Next(2, 10);
            int dividend = divisor * quotient;
            answer = dividend / divisor + c;
            expression = $"{dividend} ÷ {divisor} + {c}";
        }
    }

    private int[] BuildOptions(int correct, int tier, out int correctIndex)
    {
        var set = new HashSet<int> { correct };
        int spread = Math.Max(2, 2 + tier);

        int safety = 32;
        while (set.Count < 3 && safety-- > 0)
        {
            int delta = rng.Next(1, spread + 1) * (rng.Next(2) == 0 ? -1 : 1);
            int candidate = correct + delta;
            if (candidate < 0) candidate = correct + Math.Abs(delta);
            if (candidate != correct) set.Add(candidate);
        }
        while (set.Count < 3) set.Add(correct + set.Count);

        var list = new List<int>(set);
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        correctIndex = list.IndexOf(correct);
        return list.ToArray();
    }
}
