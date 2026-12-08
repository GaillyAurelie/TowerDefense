namespace TowerDefense.Core;

public class GameSession : IUpdatable
{
    public Game Game { get; }
    public WaveManager Waves { get; }
    public GameState State { get; private set; }

    public GameSession(Game game, WaveManager waves)
    {
        Game = game;
        Waves = waves;
        State = GameState.Playing;
    }

    public void Update(double dt)
    {
        if (State is not GameState.Playing) { return; }
        Waves.Update(dt);
        Game.Update(dt);

        if (Game.IsGameOver)
        {
            State = GameState.Lost;
        }
        else if (Waves.AllWavesCompleted)
        {
            State = GameState.Won;
        }
    }
}