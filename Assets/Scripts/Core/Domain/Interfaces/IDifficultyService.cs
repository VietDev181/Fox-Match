public interface IDifficultyService
{
    int Tier { get; }
    float RunSpeed { get; }
    float GateSpacing { get; }
    float TimeAlive { get; }

    void Tick(float dt);
    void ResetDifficulty();
}
