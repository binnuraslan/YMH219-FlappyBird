using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using GeceUcusu.Models;

namespace GeceUcusu.Views;

/// <summary>Bir engel çiftinin (üst ve alt ağaç gövdesi) görseli.</summary>
public sealed class ObstacleView
{
    private static readonly IBrush TrunkBrush = new LinearGradientBrush
    {
        StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
        EndPoint = new RelativePoint(1, 0, RelativeUnit.Relative),
        GradientStops =
        {
            new GradientStop(Color.Parse("#2B1D16"), 0),
            new GradientStop(Color.Parse("#5B4232"), 0.45),
            new GradientStop(Color.Parse("#2B1D16"), 1)
        }
    };

    private static readonly IBrush MossBrush = new SolidColorBrush(Color.Parse("#4E8A4A"));

    public ObstacleView()
    {
        Top = CreateTrunk(new Thickness(0, 0, 0, 8), new CornerRadius(0, 0, 8, 8));
        Bottom = CreateTrunk(new Thickness(0, 8, 0, 0), new CornerRadius(8, 8, 0, 0));
    }

    public Border Top { get; }

    public Border Bottom { get; }

    /// <summary>Gövdeleri motor içindeki engelin konumuna taşır.</summary>
    public void Update(ObstaclePair obstacle)
    {
        Place(Top, obstacle.TopHitbox);
        Place(Bottom, obstacle.BottomHitbox);
    }

    private static void Place(Border border, Hitbox box)
    {
        Canvas.SetLeft(border, box.X);
        Canvas.SetTop(border, box.Y);
        border.Width = box.Width;
        border.Height = Math.Max(0, box.Height);
    }

    private static Border CreateTrunk(Thickness mossEdge, CornerRadius corners)
    {
        return new Border
        {
            Background = TrunkBrush,
            BorderBrush = MossBrush,
            BorderThickness = mossEdge,
            CornerRadius = corners
        };
    }
}
