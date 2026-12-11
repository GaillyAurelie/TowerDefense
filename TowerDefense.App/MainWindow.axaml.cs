using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.Interactivity;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Avalonia.Input;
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

    private static GameSession CreateSession(bool isEndless)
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
        var manager = new WaveManager(game, waves, factory, isEndless);
        return new GameSession(game, manager);
    }

    private static GameViewModel CreateViewModel()
    {
        string scoresPath = System.IO.Path.Combine(AppContext.BaseDirectory, "scores.json");
        var scoreBoard = new ScoreBoard(new JsonScoreStorage(scoresPath));

        return new GameViewModel(CreateSession, scoreBoard);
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
                ArrowTower => Brushes.Brown,
                CannonTower => Brushes.MidnightBlue,
                IceTower => Brushes.Cyan,
                _ => Brushes.HotPink
            };
            AddShape(new Ellipse(), tower.Position.X * TileSize + 5, tower.Position.Y * TileSize + 5,
            TileSize - 10, TileSize - 10, color);

            var levelBadge = new Border
            {
                Width = TileSize,
                Height = TileSize,
                IsHitTestVisible = false,
                Child = new TextBlock
                {
                    Text = tower.Level.ToString(),
                    Foreground = Brushes.Black,
                    FontSize = 18,
                    FontWeight = FontWeight.Bold,
                    HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                    VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
                }
            };

            Canvas.SetLeft(levelBadge, tower.Position.X * TileSize);
            Canvas.SetTop(levelBadge, tower.Position.Y * TileSize);
            GameCanvas.Children.Add(levelBadge);


            if (tower.IsFiring && tower.LastTarget != null)
            {
                var line = new Line
                {
                    StartPoint = new Avalonia.Point((tower.Position.X + 0.5) * TileSize, (tower.Position.Y + 0.5) * TileSize),
                    EndPoint = new Avalonia.Point((tower.LastTarget.X + 0.5) * TileSize, (tower.LastTarget.Y + 0.5) * TileSize),
                    Stroke = color,
                    StrokeThickness = 3
                };
                GameCanvas.Children.Add(line);

            }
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

            double ratio = (double)enemy.Health / enemy.MaxHealth;
            double barX = (enemy.X + 0.5) * TileSize - 15;
            double barY = (enemy.Y + 0.5) * TileSize - 18;
            AddShape(new Rectangle(), barX, barY, 30, 4, Brushes.DarkRed);
            AddShape(new Rectangle(), barX, barY, 30 * ratio, 4, Brushes.LimeGreen);
        }

        if (vm.SelectedTile != null)
        {
            var highlight = new Rectangle
            {
                Width = TileSize - 2,
                Height = TileSize - 2,
                Stroke = Brushes.Yellow,
                StrokeThickness = 3,
                Fill = Brushes.Transparent
            };
            Canvas.SetLeft(highlight, vm.SelectedTile.X * TileSize);
            Canvas.SetTop(highlight, vm.SelectedTile.Y * TileSize);
            GameCanvas.Children.Add(highlight);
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


    private void OnCanvasPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (DataContext is not GameViewModel vm) return;

        var point = e.GetPosition(GameCanvas);
        int x = (int)(point.X / TileSize);
        int y = (int)(point.Y / TileSize);

        GameMap map = vm.Session.Game.Map;

        if (x >= 0 && x < map.Width && y >= 0 && y < map.Height
            && map.CanBuildAt(x, y))
        {
            vm.SelectedTile = new Position(x, y);
        }
        else
        {
            vm.SelectedTile = null;
        }
    }

    private void OnBuildArrowTowerClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.TryBuildTower(new ArrowTower(vm.SelectedTile));
        }
    }

    private void OnBuildCannonTowerClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.TryBuildTower(new CannonTower(vm.SelectedTile));
        }
    }

    private void OnBuildIceTowerClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.TryBuildTower(new IceTower(vm.SelectedTile));
        }
    }

    private void OnLevelUpTowerClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.TryUpgradeSelectedTower();
        }
    }

    private void OnSellTowerClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.TrySellSelectedTower();
        }
    }

    private void OnClosestStrategyClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.SetSelectedTowerStrategy(new ClosestTargeting());
        }
    }

    private void OnWeakestStrategyClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.SetSelectedTowerStrategy(new WeakestTargeting());
        }
    }

    private void OnMostAdvancedStrategyClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm && vm.SelectedTile != null)
        {
            vm.SetSelectedTowerStrategy(new MostAdvancedTargeting());
        }
    }

    private void OnStartGameClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm)
        {
            vm.StartGame();
        }
    }

    private void OnRestartGameClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm)
        {
            vm.RestartGame();
        }
    }

    private void OnSaveScoreClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm)
        {
            vm.SaveHighScore();
        }
    }
}