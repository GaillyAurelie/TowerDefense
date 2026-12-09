using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.Interactivity;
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
        string wavesPath = Path.Combine(AppContext.BaseDirectory, "waves.json");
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
        }
    }

    private void OnStartWaveClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is GameViewModel vm)
        {
            vm.StartNextWave();
        }
    }
}