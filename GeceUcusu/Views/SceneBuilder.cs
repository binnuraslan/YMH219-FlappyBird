using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using GeceUcusu.Engine;

namespace GeceUcusu.Views;

/// <summary>Hareket etmeyen arka plan öğelerini (gökyüzü, ay, yıldızlar, zemin) oluşturur.</summary>
public static class SceneBuilder
{
    public static void AddBackground(Canvas canvas)
    {
        canvas.Background = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(0, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#0B1430"), 0),
                new GradientStop(Color.Parse("#1E2E5C"), 0.7),
                new GradientStop(Color.Parse("#2F3F6B"), 1)
            }
        };

        // Sabit tohum: yıldızlar her açılışta aynı yerde olsun.
        var random = new Random(7);
        for (int i = 0; i < 60; i++)
        {
            double size = random.NextDouble() < 0.2 ? 3 : 2;
            var star = new Ellipse
            {
                Width = size,
                Height = size,
                Fill = Brushes.White,
                Opacity = 0.35 + random.NextDouble() * 0.6
            };
            Canvas.SetLeft(star, random.NextDouble() * GameEngine.FieldWidth);
            Canvas.SetTop(star, random.NextDouble() * (GameEngine.GroundY - 80));
            canvas.Children.Add(star);
        }

        var moon = new Ellipse
        {
            Width = 70,
            Height = 70,
            Fill = new SolidColorBrush(Color.Parse("#F3EBCB")),
            Opacity = 0.9
        };
        Canvas.SetLeft(moon, 640);
        Canvas.SetTop(moon, 40);
        canvas.Children.Add(moon);
    }

    public static void AddGround(Canvas canvas)
    {
        var ground = new Border
        {
            Width = GameEngine.FieldWidth,
            Height = GameEngine.GroundHeight,
            Background = new SolidColorBrush(Color.Parse("#1C2A1E")),
            BorderBrush = new SolidColorBrush(Color.Parse("#3F6B3A")),
            BorderThickness = new Thickness(0, 6, 0, 0)
        };
        Canvas.SetLeft(ground, 0);
        Canvas.SetTop(ground, GameEngine.GroundY);
        canvas.Children.Add(ground);
    }
}
