public class LivesModel
{
    public int Current { get; private set; }
    public int Max { get; }

    public LivesModel(int max)
    {
        Max = max;
        Current = max;
    }

    public void Lose() { if (Current > 0) Current--; }
    public void Reset() { Current = Max; }
    public bool IsDead => Current <= 0;
}
