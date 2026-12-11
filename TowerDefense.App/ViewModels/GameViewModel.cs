using System;
using System.Linq;
using System.Collections.Generic;
using TowerDefense.Core;

namespace TowerDefense.App.ViewModels;

public class GameViewModel : ViewModelBase
{
    private readonly Func<bool, GameSession> sessionFactory;
    private GameSession session;
    private readonly ScoreBoard scoreBoard;
    private Position? selectedTile;
    private bool scoreRecorded;
    private string playername = string.Empty;
    private string statusMessage = string.Empty;
    private double statusMessageTimer;
    private bool hasSaveScore;
    private bool isEndlessMode;

    public bool IsGameStarted { get; private set; }
    public bool IsStartMenuVisible => !IsGameStarted;
    public bool IsGameOver { get; private set; }
    public bool IsInTopScores { get; private set; }
    public bool IsNotInTopScores => IsGameOver && !IsInTopScores;
    public string EndGameTitle { get; private set; } = string.Empty;
    public bool CanEnterName => IsInTopScores && !HasSaveScore;
    public bool HasStatusMessage => !string.IsNullOrEmpty(statusMessage);

    public IReadOnlyList<ScoreEntry> TopScores => scoreBoard.Entries;
    public int FinalScore { get; private set; }
    public int FinalWave { get; private set; }
    public int FinalBaseHealth { get; private set; }
    public int FinalGold { get; private set; }


    public GameViewModel(Func<bool, GameSession> sessionFactory, ScoreBoard scoreBoard)
    {
        this.sessionFactory = sessionFactory;
        this.session = sessionFactory(false);
        this.scoreBoard = scoreBoard;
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
        get
        {
            if (session.Waves.IsEndLess)
            {
                return $"Vague {session.Waves.WaveNumber} (∞)";
            }
            return "Vague " + session.Waves.WaveNumber + " / " + session.Waves.TotalWaves;
        }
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
            OnPropertyChanged(nameof(SelectedTower));
            OnPropertyChanged(nameof(SelectedTowerStrategy));
        }
    }

    public string SelectedTowerStrategy
    {
        get { return SelectedTower != null ? $"Cible : {SelectedTower.Targeting.Name}" : "Aucune tour sélectionnée"; }
    }

    public string NamePlayer
    {
        get { return playername; }
        set
        {
            playername = value;
            OnPropertyChanged(nameof(NamePlayer));
        }
    }

    public bool HasSaveScore
    {
        get { return hasSaveScore; }
        private set
        {
            hasSaveScore = value;
            OnPropertyChanged(nameof(HasSaveScore));
            OnPropertyChanged(nameof(CanEnterName));
        }
    }

    public bool IsEndlessMode
    {
        get { return isEndlessMode; }
        set
        {
            isEndlessMode = value;
            OnPropertyChanged(nameof(IsEndlessMode));
        }
    }

    public string StatusMessage
    {
        get { return statusMessage; }
        private set
        {
            statusMessage = value;
            OnPropertyChanged(nameof(StatusMessage));
            OnPropertyChanged(nameof(HasStatusMessage));
        }
    }

    public void Tick(double dt)
    {
        if (!IsGameStarted || IsGameOver)
        {
            return;
        }

        dt = Math.Min(dt, 0.1);

        if (statusMessageTimer > 0)
        {
            statusMessageTimer -= dt;
            if (statusMessageTimer <= 0)
            {
                StatusMessage = string.Empty;
            }
        }

        session.Update(dt);

        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(WaveText));
        OnPropertyChanged(nameof(State));

        bool isVictory = session.Waves.AllWavesCompleted && BaseHealth > 0;
        bool isDefeat = BaseHealth <= 0;

        if ((isVictory || isDefeat) && !scoreRecorded)
        {
            scoreRecorded = true;
            IsGameOver = true;
            EndGameTitle = isVictory ? "Victoire !" : "Défaite...";

            FinalWave = session.Waves.WaveNumber;
            FinalBaseHealth = Math.Max(0, BaseHealth);
            FinalGold = Gold;

            FinalScore = ScoreBoard.ComputeScore(session.Game, FinalWave);
            IsInTopScores = scoreBoard.IsInTopScores(FinalScore);
            HasSaveScore = false;
            NamePlayer = string.Empty;


            OnPropertyChanged(nameof(IsGameOver));
            OnPropertyChanged(nameof(IsInTopScores));
            OnPropertyChanged(nameof(IsNotInTopScores));
            OnPropertyChanged(nameof(CanEnterName));
            OnPropertyChanged(nameof(EndGameTitle));
            OnPropertyChanged(nameof(TopScores));
            OnPropertyChanged(nameof(FinalScore));
            OnPropertyChanged(nameof(FinalWave));
            OnPropertyChanged(nameof(FinalBaseHealth));
            OnPropertyChanged(nameof(FinalGold));
        }
    }

    public void StartGame()
    {
        session = sessionFactory(isEndlessMode);
        IsGameStarted = true;

        OnPropertyChanged(nameof(Session));
        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(WaveText));
        OnPropertyChanged(nameof(State));
        OnPropertyChanged(nameof(IsGameStarted));
        OnPropertyChanged(nameof(IsStartMenuVisible));
    }

    public void RestartGame()
    {
        session = sessionFactory(isEndlessMode);
        selectedTile = null;
        scoreRecorded = false;
        IsGameOver = false;
        IsInTopScores = false;
        IsGameStarted = false;
        HasSaveScore = false;
        NamePlayer = string.Empty;

        OnPropertyChanged(nameof(Session));
        OnPropertyChanged(nameof(Gold));
        OnPropertyChanged(nameof(BaseHealth));
        OnPropertyChanged(nameof(WaveText));
        OnPropertyChanged(nameof(State));
        OnPropertyChanged(nameof(SelectedTile));
        OnPropertyChanged(nameof(SelectedTower));
        OnPropertyChanged(nameof(SelectedTowerStrategy));
        OnPropertyChanged(nameof(IsGameOver));
        OnPropertyChanged(nameof(IsInTopScores));
        OnPropertyChanged(nameof(IsNotInTopScores));
        OnPropertyChanged(nameof(IsGameStarted));
        OnPropertyChanged(nameof(IsStartMenuVisible));
    }

    public bool TryBuildTower(Tower tower)
    {
        if (selectedTile == null)
            return false;

        bool success = session.Game.TryPlaceTower(tower);

        if (success)
        {
            StatusMessage = string.Empty;
            OnPropertyChanged(nameof(Gold));
            SelectedTile = null;
        }
        else if (SelectedTower != null)
        {
            ShowStatusMessage("Une tour est déjà sur cette case.");
        }
        else
        {
            ShowStatusMessage("Pas assez d'or.");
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
            StatusMessage = string.Empty;
            OnPropertyChanged(nameof(Gold));
            OnPropertyChanged(nameof(SelectedTower));
        }
        else
        {
            ShowStatusMessage("Pas assez d'or.");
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
            OnPropertyChanged(nameof(SelectedTowerStrategy));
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

    public void SaveHighScore()
    {
        if (!IsInTopScores || HasSaveScore)
        {
            return;
        }

        scoreBoard.Add(FinalScore, NamePlayer);
        HasSaveScore = true;
        OnPropertyChanged(nameof(TopScores));
    }

    public void ShowStatusMessage(string message, double duration = 3.0)
    {
        StatusMessage = message;
        statusMessageTimer = duration;
    }
}