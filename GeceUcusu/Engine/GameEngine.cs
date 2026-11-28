using GeceUcusu.Models;

namespace GeceUcusu.Engine;

/// <summary>
/// Oyunun kurallarını ve durumunu yönetir. Arayüzden bağımsızdır:
/// pencere her zamanlayıcı adımında Update'i çağırır, sonra nesneleri çizer.
/// </summary>
public sealed class GameEngine
{
    public const double FieldWidth = 800;
    public const double FieldHeight = 500;
    public const double GroundHeight = 56;
    public const double GroundY = FieldHeight - GroundHeight;

    public const double PlayerStartX = 170;
    public const double PlayerStartY = 210;

    public const int ObstacleCount = 3;
    public const double ObstacleSpacing = 290;
    public const double FirstObstacleX = FieldWidth + 120;

    /// <summary>Kaç puanda bir seviye atlanır.</summary>
    public const int PointsPerLevel = 5;

    // Boşluk tavana veya zemine fazla yaklaşmasın.
    private const double GapMargin = 50;

    private readonly Random _random;
    private readonly List<ObstaclePair> _obstacles = new();

    public GameEngine(Difficulty difficulty, Random? random = null)
    {
        _random = random ?? new Random();
        Difficulty = difficulty;
        Player = new Player(PlayerStartX, PlayerStartY);

        for (int i = 0; i < ObstacleCount; i++)
            _obstacles.Add(new ObstaclePair(0, 0, difficulty.GapHeight, GroundY));

        Reset();
    }

    public event EventHandler? StateChanged;

    public event EventHandler? ScoreChanged;

    public Difficulty Difficulty { get; private set; }

    public Player Player { get; }

    public IReadOnlyList<ObstaclePair> Obstacles => _obstacles;

    public GameState State { get; private set; }

    public int Score { get; private set; }

    public int Level => Score / PointsPerLevel + 1;

    /// <summary>Engellerin sola kayma hızı (piksel/saniye); seviye arttıkça artar.</summary>
    public double Speed => Difficulty.BaseSpeed + (Level - 1) * Difficulty.SpeedIncreasePerLevel;

    /// <summary>Yeni oyun için her şeyi başlangıç durumuna getirir.</summary>
    public void Reset(Difficulty? difficulty = null)
    {
        if (difficulty is not null && difficulty != Difficulty)
        {
            Difficulty = difficulty;
            // Boşluk yüksekliği zorluğa bağlı olduğu için engeller yeniden oluşturulur.
            for (int i = 0; i < _obstacles.Count; i++)
                _obstacles[i] = new ObstaclePair(0, 0, difficulty.GapHeight, GroundY);
        }

        Player.Reset(PlayerStartX, PlayerStartY);
        for (int i = 0; i < _obstacles.Count; i++)
            _obstacles[i].Reposition(FirstObstacleX + i * ObstacleSpacing, NextGapY());

        Score = 0;
        ScoreChanged?.Invoke(this, EventArgs.Empty);
        SetState(GameState.Ready);
    }

    /// <summary>Kanat çırpma tuşu. Hazır durumdaysa oyunu da başlatır.</summary>
    public void Flap()
    {
        if (State == GameState.Ready)
            SetState(GameState.Running);

        if (State == GameState.Running)
            Player.Flap(Difficulty.FlapVelocity);
    }

    public void TogglePause()
    {
        if (State == GameState.Running)
            SetState(GameState.Paused);
        else if (State == GameState.Paused)
            SetState(GameState.Running);
    }

    /// <summary>Oyun çalışıyorsa duraklatır (örneğin pencere odağı kaybedince).</summary>
    public void Pause()
    {
        if (State == GameState.Running)
            SetState(GameState.Paused);
    }

    /// <summary>Oyun döngüsünün tek adımı.</summary>
    public void Update(double deltaSeconds)
    {
        if (State != GameState.Running || deltaSeconds <= 0)
            return;

        Player.Update(Difficulty.Gravity, deltaSeconds);
        MoveObstacles(Speed * deltaSeconds);
        UpdateScore();
        CheckCollisions();
    }

    private void MoveObstacles(double distance)
    {
        foreach (ObstaclePair obstacle in _obstacles)
            obstacle.MoveLeft(distance);

        foreach (ObstaclePair obstacle in _obstacles)
        {
            // Ekranın solundan tamamen çıkan engel en sağdakinin arkasına taşınır.
            if (obstacle.Right < 0)
            {
                double lastX = _obstacles.Max(o => o.X);
                obstacle.Reposition(lastX + ObstacleSpacing, NextGapY());
            }
        }
    }

    private void UpdateScore()
    {
        foreach (ObstaclePair obstacle in _obstacles)
        {
            if (!obstacle.IsPassed && obstacle.Right < Player.X)
            {
                obstacle.MarkPassed();
                Score++;
                ScoreChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    private void CheckCollisions()
    {
        if (Player.Bottom >= GroundY)
        {
            Player.LandOn(GroundY);
            SetState(GameState.GameOver);
            return;
        }

        if (_obstacles.Any(o => Player.CollidesWith(o)))
            SetState(GameState.GameOver);
    }

    private double NextGapY()
    {
        double min = GapMargin;
        double max = Math.Max(min, GroundY - GapMargin - Difficulty.GapHeight);
        return min + _random.NextDouble() * (max - min);
    }

    private void SetState(GameState state)
    {
        if (State == state)
            return;

        State = state;
        StateChanged?.Invoke(this, EventArgs.Empty);
    }
}
