using System;
using TowerDefense.Core;

namespace TowerDefense.App.ViewModels;

public class GameViewModel : ViewModelBase
{
    private readonly GameSession session;

    public GameViewModel(GameSession session)
    {
        this.session = session;
    }

    public GameSession Session
    {
        get { return session; }
    }

    public int Gold
    {
        get { return session.Game.Gold; }
    }

    public int BaseHealth
    {
        get { return session.Game.baseHealth; }
    }

    public string WaveText
    {
        get { return "Vague " + session.Waves.WaveNumber + " / " + session.Waves.TotalWaves; }
    }

    public GameState State
    {
        get { return session.State; }
    }

    public void Tick(double dt)
    {
        dt = Math.Min(dt, 0.1);

        session.Update(dt);

        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(WaveText));
        OnPropertyChanged(nameof(State));
    }

    public void StartNextWave()
    {
        session.Waves.StartNextWave();
        OnPropertyChanged(nameof(WaveText));
    }
}