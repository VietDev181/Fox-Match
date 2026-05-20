using System;

public interface ILivesService
{
    int Current { get; }
    int Max { get; }

    event Action<int> OnLivesChanged;
    event Action OnAllLivesLost;

    void LoseLife();
    void ResetLives();
}
