using UnityEngine;

public class LaneSystem : MonoBehaviour
{
    [SerializeField] private float laneWidth = 2.5f;
    [SerializeField] private int laneCount = 3;

    public int LaneCount => laneCount;
    public int CenterLane => laneCount / 2;
    public float LaneWidth => laneWidth;

    public float GetLaneX(int laneIndex)
    {
        int clamped = Mathf.Clamp(laneIndex, 0, laneCount - 1);
        return (clamped - CenterLane) * laneWidth;
    }
}
