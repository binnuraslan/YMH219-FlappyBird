using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using GeceUcusu.Models;

namespace GeceUcusu.Views;

/// <summary>Ateş böceğinin görseli. Oyun motorundaki Player nesnesini takip eder.</summary>
public sealed class PlayerView : Canvas
{
    private readonly RotateTransform _rotation = new();
    private readonly Ellipse _frontWing;
    private readonly Ellipse _backWing;

    public PlayerView()
    {
        Width = Player.DefaultWidth;
        Height = Player.DefaultHeight;
        RenderTransform = _rotation;
        RenderTransformOrigin = RelativePoint.Center;

        // Arkadaki ışık halesi
        Add(new Ellipse
        {
            Width = 64, Height = 54,
            Fill = new RadialGradientBrush
            {
                GradientStops =
                {
                    new GradientStop(Color.Parse("#90F5E663"), 0),
                    new GradientStop(Color.Parse("#00F5E663"), 1)
                }
            }
        }, -16, -12);

        _backWing = Add(Wing(), 10, -4);

        // Parlayan karın
        Add(new Ellipse { Width = 20, Height = 16, Fill = new SolidColorBrush(Color.Parse("#F8EF6A")) }, 0, 9);
        // Gövde
        Add(new Ellipse { Width = 22, Height = 16, Fill = new SolidColorBrush(Color.Parse("#4A3426")) }, 14, 8);
        // Baş
        Add(new Ellipse { Width = 11, Height = 11, Fill = new SolidColorBrush(Color.Parse("#2E211A")) }, 30, 9);
        // Göz
        Add(new Ellipse { Width = 4, Height = 4, Fill = Brushes.White }, 35, 11);

        _frontWing = Add(Wing(), 16, -2);
    }

    /// <summary>Konumu, eğimi ve kanat çırpışını günceller.</summary>
    public void Update(Player player, double timeSeconds)
    {
        SetLeft(this, player.X);
        SetTop(this, player.Y);

        // Düşerken burnu aşağı, yükselirken yukarı baksın.
        _rotation.Angle = Math.Clamp(player.VelocityY / 12, -25, 55);

        // Kanatlar zamana göre hafifçe çırpsın.
        double wingScale = 0.55 + 0.45 * Math.Abs(Math.Sin(timeSeconds * 18));
        _frontWing.RenderTransform = new ScaleTransform(1, wingScale);
        _backWing.RenderTransform = new ScaleTransform(1, wingScale);
    }

    private static Ellipse Wing()
    {
        return new Ellipse
        {
            Width = 18, Height = 14,
            Fill = new SolidColorBrush(Color.Parse("#99D8ECFF")),
            RenderTransformOrigin = new RelativePoint(0.5, 1, RelativeUnit.Relative)
        };
    }

    private T Add<T>(T shape, double left, double top) where T : Control
    {
        SetLeft(shape, left);
        SetTop(shape, top);
        Children.Add(shape);
        return shape;
    }
}
