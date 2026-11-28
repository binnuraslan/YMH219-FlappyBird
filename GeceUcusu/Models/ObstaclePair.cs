namespace GeceUcusu.Models;

/// <summary>Arasında geçiş boşluğu olan üst ve alt ağaç gövdesi.</summary>
public sealed class ObstaclePair : GameObject
{
    public const double DefaultWidth = 72;

    private readonly double _groundY;

    public ObstaclePair(double x, double gapY, double gapHeight, double groundY)
        : base(x, 0, DefaultWidth, groundY)
    {
        if (gapHeight <= 0)
            throw new ArgumentOutOfRangeException(nameof(gapHeight), "Boşluk yüksekliği pozitif olmalıdır.");

        _groundY = groundY;
        GapHeight = gapHeight;
        GapY = gapY;
    }

    /// <summary>Boşluğun üst kenarının Y konumu.</summary>
    public double GapY { get; private set; }

    public double GapHeight { get; }

    public double GapBottom => GapY + GapHeight;

    /// <summary>Oyuncu bu engeli geçtiyse true; aynı engel iki kez puan vermesin.</summary>
    public bool IsPassed { get; private set; }

    public Hitbox TopHitbox => new(X, 0, Width, GapY);

    public Hitbox BottomHitbox => new(X, GapBottom, Width, _groundY - GapBottom);

    public void MoveLeft(double distance)
    {
        X -= distance;
    }

    public void MarkPassed()
    {
        IsPassed = true;
    }

    /// <summary>Ekrandan çıkan engeli yeni konum ve boşlukla tekrar kullanır.</summary>
    public void Reposition(double x, double gapY)
    {
        X = x;
        GapY = gapY;
        IsPassed = false;
    }

    public override IReadOnlyList<Hitbox> GetHitboxes() => new[] { TopHitbox, BottomHitbox };
}
