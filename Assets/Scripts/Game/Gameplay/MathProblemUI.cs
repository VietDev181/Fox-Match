using TMPro;
using UnityEngine;

public class MathProblemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI expressionText;

    private GateSpawner spawner;

    public void Initialize(GateSpawner spawner)
    {
        this.spawner = spawner;
        this.spawner.OnActiveProblemChanged += HandleProblemChanged;
    }

    private void HandleProblemChanged(MathProblem problem)
    {
        if (expressionText == null) return;
        expressionText.text = problem != null ? problem.Expression + " = ?" : string.Empty;
    }

    private void OnDestroy()
    {
        if (spawner != null) spawner.OnActiveProblemChanged -= HandleProblemChanged;
    }
}
