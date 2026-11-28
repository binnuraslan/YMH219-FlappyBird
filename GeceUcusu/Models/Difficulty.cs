namespace GeceUcusu.Models;

/// <summary>Zorluk seviyesine göre değişen oyun ayarları.</summary>
public sealed record Difficulty(
    string Name,
    double Gravity,
    double FlapVelocity,
    double BaseSpeed,
    double SpeedIncreasePerLevel,
    double GapHeight)
{
    public static Difficulty Easy { get; } = new("Kolay", 1250, -400, 150, 12, 190);

    public static Difficulty Normal { get; } = new("Normal", 1400, -430, 190, 18, 160);

    public static Difficulty Hard { get; } = new("Zor", 1550, -460, 230, 24, 135);

    public static IReadOnlyList<Difficulty> All { get; } = new[] { Easy, Normal, Hard };

    // ComboBox içinde adı görünsün.
    public override string ToString() => Name;
}
