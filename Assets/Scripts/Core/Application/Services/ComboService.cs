using System;

public class ComboService : IComboService
{
    private readonly ComboModel model = new ComboModel();

    public int Streak => model.Streak;
    public int Best => model.Best;
    public float Multiplier => model.Multiplier;

    public event Action<int, float> OnComboChanged;

    public void Increment()
    {
        model.Increment();
        OnComboChanged?.Invoke(model.Streak, model.Multiplier);
    }

    public void Reset()
    {
        model.Reset();
        OnComboChanged?.Invoke(model.Streak, model.Multiplier);
    }
}
