using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using GeceUcusu.Engine;
using GeceUcusu.Models;
using GeceUcusu.Services;
using GeceUcusu.Views;

namespace GeceUcusu;

public partial class MainWindow : Window
{
    // Çok uzun bir duraksamadan sonra oyuncu bir anda yere çakılmasın.
    private const double MaxFrameSeconds = 0.05;

    private readonly GameEngine _engine = new(Difficulty.Normal);
    private readonly HighScoreStore _highScores = new();
    private readonly DispatcherTimer _timer;
    private readonly Stopwatch _clock = new();

    private readonly PlayerView _playerView = new();
    private readonly List<ObstacleView> _obstacleViews = new();
    private readonly TextBlock _scoreOverlay = new();
    private readonly Border _messagePanel = new();
    private readonly TextBlock _messageTitle = new();
    private readonly TextBlock _messageBody = new();

    private TimeSpan _lastTick;
    private bool _isNewRecord;
    private string? _storageError;

    public MainWindow()
    {
        InitializeComponent();

        DifficultyBox.ItemsSource = Difficulty.All;
        DifficultyBox.SelectedItem = _engine.Difficulty;

        BuildScene();

        _highScores.Load();
        _storageError = _highScores.LastError;

        _engine.StateChanged += (_, _) => OnStateChanged();
        _engine.ScoreChanged += (_, _) => UpdateHud();

        // Tunnel: tuş olayı önce pencereye gelir; Boşluk odaklı butonu tetiklemez.
        AddHandler(KeyDownEvent, Window_KeyDown, RoutingStrategies.Tunnel);
        GameCanvas.PointerPressed += (_, _) => _engine.Flap();

        // Başka pencereye geçilince oyun kendiliğinden duraklasın.
        Deactivated += (_, _) => _engine.Pause();

        // Oyun döngüsü: yaklaşık saniyede 60 adım.
        _timer = new DispatcherTimer(TimeSpan.FromMilliseconds(15), DispatcherPriority.Render, Timer_Tick);
        Opened += (_, _) => StartLoop();
        Closed += (_, _) => _timer.Stop();

        RenderScene();
        UpdateHud();
        UpdateOverlay();
        UpdateControls();
    }

    /// <summary>Oyun döngüsünün bir adımını çalıştırır ve sahneyi çizer.</summary>
    public void AdvanceFrame(double deltaSeconds)
    {
        _engine.Update(Math.Min(deltaSeconds, MaxFrameSeconds));
        RenderScene();
    }

    private void StartLoop()
    {
        _clock.Restart();
        _lastTick = TimeSpan.Zero;
        _timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        TimeSpan now = _clock.Elapsed;
        double delta = (now - _lastTick).TotalSeconds;
        _lastTick = now;
        AdvanceFrame(delta);
    }

    // ---- Klavye ve butonlar ----

    private void Window_KeyDown(object? sender, KeyEventArgs e)
    {
        switch (e.Key)
        {
            case Key.Space:
            case Key.Up:
            case Key.W:
                _engine.Flap();
                break;
            case Key.P:
            case Key.Escape:
                _engine.TogglePause();
                break;
            case Key.Enter:
            case Key.R:
                StartNewGame();
                break;
            default:
                return;
        }

        e.Handled = true;
    }

    private void NewGameButton_Click(object? sender, RoutedEventArgs e) => StartNewGame();

    private void PauseButton_Click(object? sender, RoutedEventArgs e) => _engine.TogglePause();

    private void DifficultyBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        // Pencere kurulurken de çağrılır; motor henüz yoksa bekle.
        if (_engine is null || DifficultyBox.SelectedItem is not Difficulty difficulty)
            return;

        if (difficulty != _engine.Difficulty)
            StartNewGame();
    }

    private void StartNewGame()
    {
        var difficulty = DifficultyBox.SelectedItem as Difficulty ?? _engine.Difficulty;
        _isNewRecord = false;
        _engine.Reset(difficulty);

        // Zorluk değişince engel nesneleri yenilenir.
        RenderScene();
        UpdateHud();
        UpdateOverlay();
        UpdateControls();
    }

    // ---- Oyun durumu ----

    private void OnStateChanged()
    {
        if (_engine.State == GameState.GameOver)
        {
            _isNewRecord = _highScores.TrySetRecord(_engine.Difficulty.Name, _engine.Score);
            _storageError = _highScores.LastError;
        }

        UpdateHud();
        UpdateOverlay();
        UpdateControls();
    }

    // ---- Çizim ----

    private void BuildScene()
    {
        SceneBuilder.AddBackground(GameCanvas);

        foreach (ObstaclePair _ in _engine.Obstacles)
        {
            var view = new ObstacleView();
            _obstacleViews.Add(view);
            GameCanvas.Children.Add(view.Top);
            GameCanvas.Children.Add(view.Bottom);
        }

        SceneBuilder.AddGround(GameCanvas);
        GameCanvas.Children.Add(_playerView);

        _scoreOverlay.FontSize = 44;
        _scoreOverlay.FontWeight = FontWeight.Bold;
        _scoreOverlay.Foreground = Brushes.White;
        _scoreOverlay.Width = GameEngine.FieldWidth;
        _scoreOverlay.TextAlignment = TextAlignment.Center;
        Canvas.SetTop(_scoreOverlay, 18);
        GameCanvas.Children.Add(_scoreOverlay);

        _messageTitle.FontSize = 34;
        _messageTitle.FontWeight = FontWeight.Bold;
        _messageTitle.Foreground = new SolidColorBrush(Color.Parse("#F8EF6A"));
        _messageTitle.HorizontalAlignment = HorizontalAlignment.Center;
        _messageBody.FontSize = 18;
        _messageBody.Foreground = Brushes.White;
        _messageBody.TextAlignment = TextAlignment.Center;
        _messageBody.HorizontalAlignment = HorizontalAlignment.Center;

        _messagePanel.Background = new SolidColorBrush(Color.Parse("#CC0B1022"));
        _messagePanel.CornerRadius = new CornerRadius(10);
        _messagePanel.Padding = new Thickness(28, 18);
        _messagePanel.Width = 440;
        _messagePanel.Child = new StackPanel { Spacing = 8, Children = { _messageTitle, _messageBody } };
        Canvas.SetLeft(_messagePanel, (GameEngine.FieldWidth - _messagePanel.Width) / 2);
        Canvas.SetTop(_messagePanel, 150);
        GameCanvas.Children.Add(_messagePanel);
    }

    private void RenderScene()
    {
        _playerView.Update(_engine.Player, _clock.Elapsed.TotalSeconds);

        for (int i = 0; i < _obstacleViews.Count; i++)
            _obstacleViews[i].Update(_engine.Obstacles[i]);
    }

    private void UpdateHud()
    {
        ScoreText.Text = $"Skor: {_engine.Score}";
        LevelText.Text = $"Seviye: {_engine.Level}";
        SpeedText.Text = $"Hız: {_engine.Speed:0}";
        HighScoreText.Text = $"Rekor ({_engine.Difficulty.Name}): {_highScores.Get(_engine.Difficulty.Name)}";
        _scoreOverlay.Text = _engine.State == GameState.Ready ? "" : _engine.Score.ToString();
    }

    private void UpdateOverlay()
    {
        (string title, string body) = _engine.State switch
        {
            GameState.Ready => ("Gece Uçuşu",
                "Ateş böceğini ağaçların arasından geçir.\nBaşlamak için Boşluk tuşuna bas."),
            GameState.Paused => ("Duraklatıldı", "Devam etmek için P veya Esc tuşuna bas."),
            GameState.GameOver => (_isNewRecord ? "Yeni Rekor!" : "Oyun Bitti",
                $"Skor: {_engine.Score}   ·   Seviye: {_engine.Level}\nYeni oyun için Enter tuşuna bas."),
            _ => ("", "")
        };

        if (_storageError is not null && _engine.State != GameState.Running)
            body += $"\n\n{_storageError}";

        _messageTitle.Text = title;
        _messageBody.Text = body;
        _messagePanel.IsVisible = _engine.State != GameState.Running;
    }

    private void UpdateControls()
    {
        PauseButton.IsEnabled = _engine.State is GameState.Running or GameState.Paused;
        PauseButton.Content = _engine.State == GameState.Paused ? "Devam Et" : "Duraklat";
        DifficultyBox.IsEnabled = _engine.State != GameState.Running;
    }
}
