using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace PrismPortal.Desktop.UI;

public class PrismGridBackground : Control
{
    private double _offset;
    private double _time;
    private readonly DispatcherTimer _timer;

    public PrismGridBackground()
    {
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) =>
        {
            _offset = (_offset + 0.45) % 44;
            _time += 0.02;
            InvalidateVisual();
        };
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        _timer.Start();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnDetachedFromVisualTree(e);
        _timer.Stop();
    }

    public override void Render(DrawingContext context)
    {
        // Derin uzay prizma arka planı
        var bgBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#06060C"), 0.0),
                new GradientStop(Color.Parse("#0F0B22"), 0.5),
                new GradientStop(Color.Parse("#070A16"), 1.0)
            }
        };
        context.FillRectangle(bgBrush, new Rect(Bounds.Size));

        // 1. Yüzen Neon Işık Küreleri (Mor, Turkuaz, Pembe)
        DrawGlowOrb(context, Bounds.Width * 0.22 + Math.Sin(_time) * 60, Bounds.Height * 0.28 + Math.Cos(_time * 0.8) * 40, 260, Color.FromArgb(42, 138, 92, 255));
        DrawGlowOrb(context, Bounds.Width * 0.78 + Math.Cos(_time * 0.7) * 70, Bounds.Height * 0.68 + Math.Sin(_time) * 50, 300, Color.FromArgb(32, 0, 229, 255));
        DrawGlowOrb(context, Bounds.Width * 0.52 + Math.Sin(_time * 1.2) * 50, Bounds.Height * 0.85, 220, Color.FromArgb(26, 224, 64, 251));

        // 2. Kayan Izgara Çizgileri ve Kesişim Noktaları
        var linePen = new Pen(new SolidColorBrush(Color.FromArgb(28, 138, 92, 255)), 1);
        var dotBrush = new SolidColorBrush(Color.FromArgb(75, 0, 229, 255));
        const double step = 44;

        for (double x = _offset; x < Bounds.Width; x += step)
            context.DrawLine(linePen, new Point(x, 0), new Point(x, Bounds.Height));

        for (double y = _offset; y < Bounds.Height; y += step)
        {
            context.DrawLine(linePen, new Point(0, y), new Point(Bounds.Width, y));
            for (double x = _offset; x < Bounds.Width; x += step)
                context.FillRectangle(dotBrush, new Rect(x - 1, y - 1, 2, 2));
        }
    }

        private static void DrawGlowOrb(DrawingContext context, double cx, double cy, double radius, Color centerColor)
    {
        var brush = new RadialGradientBrush
        {
            Center = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            GradientOrigin = new RelativePoint(0.5, 0.5, RelativeUnit.Relative),
            RadiusX = new RelativeScalar(0.5, RelativeUnit.Relative),
            RadiusY = new RelativeScalar(0.5, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(centerColor, 0.0),
                new GradientStop(Color.FromArgb(0, centerColor.R, centerColor.G, centerColor.B), 1.0)
            }
        };
        context.DrawEllipse(brush, null, new Point(cx, cy), radius, radius);
    }
}
