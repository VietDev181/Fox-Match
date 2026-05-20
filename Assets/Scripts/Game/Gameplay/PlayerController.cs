using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private LaneSystem lanes;
    [SerializeField] private LaneInput input;
    [SerializeField] private float laneChangeDuration = 0.12f;
    [SerializeField] private Animator animator;
    [SerializeField] private string runningBoolParam = "IsRunning";

    private IDifficultyService difficulty;
    private IGameService gameService;
    private int currentLane;
    private Tween laneTween;
    private bool isAlive = true;

    public void Initialize(IDifficultyService difficulty, IGameService gameService)
    {
        this.difficulty = difficulty;
        this.gameService = gameService;

        currentLane = lanes.CenterLane;
        var p = transform.position;
        transform.position = new Vector3(lanes.GetLaneX(currentLane), p.y, p.z);

        if (input != null)
        {
            input.OnMoveLeft += MoveLeft;
            input.OnMoveRight += MoveRight;
        }

        SetRunning(true);
        this.gameService.OnGameOver += HandleGameOver;
    }

    private void HandleGameOver(int score, int high)
    {
        isAlive = false;
        SetRunning(false);
        laneTween?.Kill();
    }

    private void Update()
    {
        if (!isAlive || difficulty == null) return;
        MoveForward();
    }

    private void MoveForward()
    {
        transform.Translate(Vector3.forward * difficulty.RunSpeed * Time.deltaTime, Space.World);
    }

    private void MoveLeft() { if (isAlive) ChangeLane(-1); }
    private void MoveRight() { if (isAlive) ChangeLane(+1); }

    private void ChangeLane(int delta)
    {
        int target = Mathf.Clamp(currentLane + delta, 0, lanes.LaneCount - 1);
        if (target == currentLane) return;
        currentLane = target;
        laneTween?.Kill();
        float targetX = lanes.GetLaneX(currentLane);
        laneTween = transform.DOMoveX(targetX, laneChangeDuration).SetEase(Ease.OutQuad);
    }

    private void SetRunning(bool running)
    {
        if (animator != null && !string.IsNullOrEmpty(runningBoolParam))
            animator.SetBool(runningBoolParam, running);
    }

    private void OnDestroy()
    {
        if (input != null)
        {
            input.OnMoveLeft -= MoveLeft;
            input.OnMoveRight -= MoveRight;
        }
        if (gameService != null) gameService.OnGameOver -= HandleGameOver;
    }
}
