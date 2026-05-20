using System;

public class LivesService : ILivesService
{
    private readonly LivesModel model;

    public int Current => model.Current;
    public int Max => model.Max;

    public event Action<int> OnLivesChanged;
    public event Action OnAllLivesLost;

    public LivesService(int maxLives)
    {
        model = new LivesModel(maxLives);
    }

    public void LoseLife()
    {
        if (model.IsDead) return;
        model.Lose();
        OnLivesChanged?.Invoke(model.Current);
        if (model.IsDead) OnAllLivesLost?.Invoke();
    }

    public void ResetLives()
    {
        model.Reset();
        OnLivesChanged?.Invoke(model.Current);
    }
}
