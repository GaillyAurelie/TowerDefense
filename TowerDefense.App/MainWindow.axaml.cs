using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.Interactivity;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using TowerDefense.App.ViewModels;
using TowerDefense.Core;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using Avalonia.Markup.Xaml.MarkupExtensions;

namespace TowerDefense.App;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer timer;
    private readonly Stopwatch stopwatch = new();
    private TimeSpan lastTick;
    private const double TileSize = 60;
    public MainWindow()
    {
        InitializeComponent();

        DataContext = CreateViewModel();

        timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        timer.Tick += OnTick;
        stopwatch.Start();
        timer.Start();
    }

    private static GameViewModel CreateViewModel()
    {
        string[] layout =
        {
            "XXBBXXBXXB",
            "PPPPPPPPPB",
            "XXBXXXBBPX",
            "BPPPPPPPPB",
            "XPBBXXXBBX",
            "BPBXXXXXXX"
        };

        var waypoints = new List<Position>
        {
             new Position(0, 1), new Position(8, 1), new Position(8, 3), new Position(1, 3), new Position(1, 5)
        };

        var map = new GameMap(layout, waypoints);
        var factory = EnemyFactory.CreateDefault();
        string wavesPath = System.IO.Path.Combine(AppContext.BaseDirectory, "waves.json");
        List<Wave> waves = new WaveLoader(factory).LoadFromFile(wavesPath);

        var game = new Game(map, 100, 20);
        var manager = new WaveManager(game, waves, factory);
        var session = new GameSession(game, manager);

        return new GameViewModel(session);
    }

    private void OnTick(object? sender, EventArgs e)
    {
        TimeSpan now = stopwatch.Elapsed;
        double dt = (now - lastTick).TotalSeconds;
        lastTick = now;

        if (DataContext is GameViewModel vm)
        {
            vm.Tick(dt);
            Render(vm);
        }
    }

    private void OnStartWaveClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm)
        {
            vm.StartNextWave();
        }
    }

    private void Render(GameViewModel vm)
    {
        GameCanvas.Children.Clear();
        GameMap map = vm.Session.Game.Map;

        for (int y = 0; y < map.Height; y++)
        {
            for (int x = 0; x < map.Width; x++)
            {
                IBrush color = map.GetTile(x, y) switch
                {
                    TileType.Path => Brushes.Tan,
                    TileType.Buildable => Brushes.DimGray,
                    _ => Brushes.DarkOliveGreen
                };
                AddShape(new Rectangle(), x * TileSize, y * TileSize, TileSize - 2, TileSize - 2, color);
            }
        }

        Position spawn = map.Waypoints[0];
        Position baseTile = map.Waypoints[map.Waypoints.Count - 1];
        AddShape(new Rectangle(), spawn.X * TileSize, spawn.Y * TileSize, TileSize - 2, TileSize - 2, Brushes.Purple);
        AddShape(new Rectangle(), baseTile.X * TileSize, baseTile.Y * TileSize, TileSize - 2, TileSize - 2, Brushes.Gold);

        foreach (Tower tower in vm.Session.Game.Towers)
        {
            IBrush color = tower switch
            {
                ArrowTower => Brushes.BurlyWood,
                CannonTower => Brushes.ForestGreen,
                IceTower => Brushes.Cyan,
                _ => Brushes.HotPink
            };
            AddShape(new Ellipse(), tower.Position.X * TileSize + 5, tower.Position.Y * TileSize + 5,
            TileSize - 10, TileSize - 10, color);
        }

        foreach (Enemy enemy in vm.Session.Game.Enemies)
        {
            IBrush color = enemy switch
            {
                Archer => Brushes.Red,
                Ogre => Brushes.LimeGreen,
                Dragon => Brushes.Khaki,
                _ => Brushes.Blue
            };
            AddShape(new Ellipse(), (enemy.X + 0.5) * TileSize - 10, (enemy.Y + 0.5) * TileSize - 10, 10, 10, color);
        }

    }

    private void AddShape(Avalonia.Controls.Shapes.Shape shape, double x, double y, double w, double h, IBrush color)
    {
        shape.Width = w;
        shape.Height = h;
        shape.Fill = color;
        Canvas.SetLeft(shape, x);
        Canvas.SetTop(shape, y);
        GameCanvas.Children.Add(shape);
    }
}