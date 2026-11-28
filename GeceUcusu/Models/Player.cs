namespace GeceUcusu.Models;

/// <summary>Oyuncunun kontrol ettiği ateş böceği.</summary>
public sealed class Player : GameObject
{
    public const double DefaultWidth = 40;
    public const double DefaultHeight = 30;

    // Görsel kenarlara takılmayı önlemek için çarpışma alanı biraz küçültülür.
    private const double HitboxInset = 5;

    private const double MaxFallSpeed = 650;

    public Player(double x, double y) : base(x, y, DefaultWidth, DefaultHeight)
    {
    }

    /// <summary>Dikey hız (piksel/saniye). Negatif değer yukarı demektir.</summary>
    public double VelocityY { get; private set; }

    public double Bottom => Y + Height;

    /// <summary>Kanat çırpar: hızı anında yukarı yönlü yapar.</summary>
    public void Flap(double flapVelocity)
    {
        VelocityY = flapVelocity;
    }

    /// <summary>Yer çekimini uygular ve konumu günceller.</summary>
    public void Update(double gravity, double deltaSeconds)
    {
        VelocityY = Math.Min(VelocityY + gravity * deltaSeconds, MaxFallSpeed);
        Y += VelocityY * deltaSeconds;

        // Tavanın dışına çıkmasın.
        if (Y < 0)
        {
            Y = 0;
            VelocityY = 0;
        }
    }

    /// <summary>Oyuncuyu zemine oturtur ve hareketini durdurur.</summary>
    public void LandOn(double groundY)
    {
        Y = groundY - Height;
        VelocityY = 0;
    }

    public void Reset(double x, double y)
    {
        X = x;
        Y = y;
        VelocityY = 0;
    }

    public override IReadOnlyList<Hitbox> GetHitboxes()
    {
        return new[]
        {
            new Hitbox(X + HitboxInset, Y + HitboxInset, Width - 2 * HitboxInset, Height - 2 * HitboxInset)
        };
    }
}
