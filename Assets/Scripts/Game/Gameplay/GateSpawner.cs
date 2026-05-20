using System;
using System.Collections.Generic;
using UnityEngine;

public class GateSpawner : MonoBehaviour
{
    [SerializeField] private AnswerGateGroup gateGroupPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private LaneSystem lanes;
    [SerializeField] private float spawnAheadDistance = 60f;
    [SerializeField] private float despawnBehindDistance = 15f;

    private IMathSessionService session;
    private IDifficultyService difficulty;
    private float nextSpawnZ;

    private readonly List<AnswerGateGroup> active = new List<AnswerGateGroup>();
    private readonly List<AnswerGateGroup> pending = new List<AnswerGateGroup>();
    private AnswerGateGroup currentActive;

    public event Action<MathProblem> OnActiveProblemChanged;

    public void Initialize(IMathSessionService session, IDifficultyService difficulty)
    {
        this.session = session;
        this.difficulty = difficulty;
        nextSpawnZ = player.position.z + spawnAheadDistance;
    }

    private void Update()
    {
        if (session == null || difficulty == null) return;

        while (nextSpawnZ < player.position.z + spawnAheadDistance)
        {
            SpawnGroup(nextSpawnZ);
            nextSpawnZ += difficulty.GateSpacing;
        }

        for (int i = active.Count - 1; i >= 0; i--)
        {
            if (active[i] == null) { active.RemoveAt(i); continue; }
            if (active[i].transform.position.z < player.position.z - despawnBehindDistance)
            {
                var g = active[i];
                pending.Remove(g);
                if (currentActive == g)
                {
                    currentActive = null;
                    TryPromoteActive();
                }
                Destroy(g.gameObject);
                active.RemoveAt(i);
            }
        }
    }

    private void SpawnGroup(float z)
    {
        MathProblem problem = session.CreateProblem();
        var group = Instantiate(gateGroupPrefab, new Vector3(0f, 0f, z), Quaternion.identity, transform);
        group.Setup(problem, lanes);
        group.OnAnswered += HandleAnswered;
        active.Add(group);
        pending.Add(group);
        TryPromoteActive();
    }

    private void HandleAnswered(AnswerGateGroup group, int chosen)
    {
        session.SubmitAnswer(group.Problem, chosen);
        pending.Remove(group);
        if (currentActive == group)
        {
            currentActive = null;
            TryPromoteActive();
        }
    }

    private void TryPromoteActive()
    {
        if (currentActive != null) return;
        if (pending.Count == 0)
        {
            OnActiveProblemChanged?.Invoke(null);
            return;
        }
        currentActive = pending[0];
        OnActiveProblemChanged?.Invoke(currentActive.Problem);
    }

    public void ClearAll()
    {
        foreach (var g in active)
            if (g != null) Destroy(g.gameObject);
        active.Clear();
        pending.Clear();
        currentActive = null;
    }
}
