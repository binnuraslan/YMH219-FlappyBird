namespace GeceUcusu.Models;

/// <summary>Oyun alanındaki tüm nesnelerin ortak temel sınıfı.</summary>
public abstract class GameObject
{
    protected GameObject(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public double X { get; protected set; }

    public double Y { get; protected set; }

    public double Width { get; }

    public double Height { get; }

    public double Right => X + Width;

    /// <summary>Her nesne çarpışma alanlarını kendi şekline göre verir.</summary>
    public abstract IReadOnlyList<Hitbox> GetHitboxes();

    /// <summary>Bu nesnenin herhangi bir alanı diğer nesneninkine değiyor mu?</summary>
    public bool CollidesWith(GameObject other)
    {
        foreach (Hitbox mine in GetHitboxes())
        foreach (Hitbox theirs in other.GetHitboxes())
        {
            if (mine.Intersects(theirs))
                return true;
        }

        return false;
    }
}
