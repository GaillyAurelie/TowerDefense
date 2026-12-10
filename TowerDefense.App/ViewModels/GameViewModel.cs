using System;
using System.Linq;
using TowerDefense.Core;

namespace TowerDefense.App.ViewModels;

public class GameViewModel : ViewModelBase
{
    private readonly GameSession session;
    private Position? selectedTile;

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
    public Position? SelectedTile
    {
        get { return selectedTile; }
        set
        {
            selectedTile = value;
            OnPropertyChanged(nameof(SelectedTile));
        }
    }

    public string SelectedTowerStrategy
    {
        get { return SelectedTower != null ? $"Cible : {SelectedTower.Targeting.Name}" : "Aucune tour sélectionnée"; }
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

    public bool TryBuildTower(Tower tower)
    {
        if (selectedTile == null)
            return false;

        bool success = session.Game.TryPlaceTower(tower);

        if (success)
        {
            OnPropertyChanged(nameof(Gold));
            SelectedTile = null;
        }

        return success;
    }

    public Tower? SelectedTower
    {
        get
        {
            if (selectedTile == null) return null;
            return session.Game.Towers.FirstOrDefault(t =>
                t.Position.X == selectedTile.X && t.Position.Y == selectedTile.Y);
        }
    }

    public bool TryUpgradeSelectedTower()
    {
        Tower? tower = SelectedTower;
        if (tower == null)
            return false;

        bool success = session.Game.TryUpgradeTower(tower);

        if (success)
        {
            OnPropertyChanged(nameof(Gold));
            OnPropertyChanged(nameof(SelectedTower));
        }

        return success;
    }

    public bool TrySellSelectedTower()
    {
        Tower? tower = SelectedTower;
        if (tower == null)
            return false;

        bool success = session.Game.SellTower(tower);

        if (success)
        {
            OnPropertyChanged(nameof(Gold));
            OnPropertyChanged(nameof(SelectedTower));
        }

        return success;
    }

    public void SetSelectedTowerStrategy(ITargetingStrategy strategy)
    {
        Tower? tower = SelectedTower;
        if (tower == null)
        {
            return;
        }
        tower.Targeting = strategy;
        OnPropertyChanged(nameof(SelectedTowerStrategy));
    }
}