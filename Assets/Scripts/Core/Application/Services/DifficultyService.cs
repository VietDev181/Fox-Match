public class DifficultyService : IDifficultyService
{
    private readonly DifficultyModel model;

    public DifficultyService(DifficultyModel model)
    {
        this.model = model;
    }

    public int Tier => model.Tier;
    public float RunSpeed => model.RunSpeed;
    public float GateSpacing => model.GateSpacing;
    public float TimeAlive => model.TimeAlive;

    public void Tick(float dt) => model.Tick(dt);
    public void ResetDifficulty() => model.Reset();
}
