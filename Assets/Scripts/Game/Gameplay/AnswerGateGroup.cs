using System;
using UnityEngine;

public class AnswerGateGroup : MonoBehaviour
{
    [SerializeField] private Gate[] gates = new Gate[3];

    public MathProblem Problem { get; private set; }
    public event Action<AnswerGateGroup, int> OnAnswered;

    private bool answered;

    public void Setup(MathProblem problem, LaneSystem lanes)
    {
        Problem = problem;
        answered = false;

        for (int i = 0; i < gates.Length && i < problem.Options.Length; i++)
        {
            var g = gates[i];
            g.Setup(problem.Options[i]);
            var pos = g.transform.localPosition;
            pos.x = lanes.GetLaneX(i);
            g.transform.localPosition = pos;
            g.OnPlayerEntered += HandleGateHit;
        }
    }

    private void HandleGateHit(Gate gate)
    {
        if (answered) return;
        answered = true;
        bool correct = gate.AnswerValue == Problem.CorrectAnswer;
        gate.RevealResult(correct);
        OnAnswered?.Invoke(this, gate.AnswerValue);
    }

    private void OnDestroy()
    {
        foreach (var g in gates)
            if (g != null) g.OnPlayerEntered -= HandleGateHit;
    }
}
