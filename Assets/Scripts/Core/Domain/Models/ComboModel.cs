public class ComboModel
{
    public int Streak { get; private set; }
    public int Best { get; private set; }

    public void Increment()
    {
        Streak++;
        if (Streak > Best) Best = Streak;
    }

    public void Reset() { Streak = 0; }

    public float Multiplier
    {
        get
        {
            if (Streak < 2) return 1f;
            if (Streak < 4) return 1.25f;
            if (Streak < 7) return 1.5f;
            if (Streak < 10) return 2f;
            if (Streak < 15) return 2.5f;
            return 3f;
        }
    }
}
