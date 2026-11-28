namespace GeceUcusu.Models;

/// <summary>Çarpışma kontrolünde kullanılan dikdörtgen alan.</summary>
public readonly record struct Hitbox(double X, double Y, double Width, double Height)
{
    public double Right => X + Width;

    public double Bottom => Y + Height;

    /// <summary>İki dikdörtgen üst üste biniyorsa true döner.</summary>
    public bool Intersects(Hitbox other)
    {
        return X < other.Right && Right > other.X && Y < other.Bottom && Bottom > other.Y;
    }
}
