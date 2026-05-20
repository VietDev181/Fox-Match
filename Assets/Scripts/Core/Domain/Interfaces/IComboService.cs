using System;

public interface IComboService
{
    int Streak { get; }
    int Best { get; }
    float Multiplier { get; }

    event Action<int, float> OnComboChanged;

    void Increment();
    void Reset();
}
