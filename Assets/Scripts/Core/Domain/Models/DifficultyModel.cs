public class DifficultyModel
{
    public int Tier { get; private set; }
    public float TimeAlive { get; private set; }
    public float RunSpeed { get; private set; }
    public float GateSpacing { get; private set; }

    public readonly float BaseSpeed;
    public readonly float MaxSpeed;
    public readonly float SpeedGrowth;
    public readonly float BaseSpacing;
    public readonly float MinSpacing;
    public readonly float SpacingShrink;

    public DifficultyModel(
        float baseSpeed = 8f,
        float maxSpeed = 22f,
        float speedGrowth = 0.15f,
        float baseSpacing = 22f,
        float minSpacing = 11f,
        float spacingShrink = 0.07f)
    {
        BaseSpeed = baseSpeed;
        MaxSpeed = maxSpeed;
        SpeedGrowth = speedGrowth;
        BaseSpacing = baseSpacing;
        MinSpacing = minSpacing;
        SpacingShrink = spacingShrink;
        RunSpeed = baseSpeed;
        GateSpacing = baseSpacing;
        Tier = 0;
    }

    public void Tick(float dt)
    {
        TimeAlive += dt;

        RunSpeed = BaseSpeed + SpeedGrowth * TimeAlive;
        if (RunSpeed > MaxSpeed) RunSpeed = MaxSpeed;

        GateSpacing = BaseSpacing - SpacingShrink * TimeAlive;
        if (GateSpacing < MinSpacing) GateSpacing = MinSpacing;

        if (TimeAlive < 20f) Tier = 0;
        else if (TimeAlive < 45f) Tier = 1;
        else if (TimeAlive < 75f) Tier = 2;
        else if (TimeAlive < 110f) Tier = 3;
        else Tier = 4;
    }

    public void Reset()
    {
        TimeAlive = 0f;
        RunSpeed = BaseSpeed;
        GateSpacing = BaseSpacing;
        Tier = 0;
    }
}
