using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace PrismPortal.Desktop.UI;

public class PrismSplashCanvas : Control
{
    private double _outerAngle;
    private double _innerAngle;
    private double _pulseTime;
    private readonly DispatcherTimer _timer;

    public PrismSplashCanvas()
    {
        Width = 220;
        Height = 220;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _timer.Tick += (_, _) =>
        {
            _outerAngle = (_outerAngle + 2.2) % 360;
            _innerAngle = (_innerAngle - 1.5 + 360) % 360;
            _pulseTime += 0.06;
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
        double cx = Bounds.Width / 2;
        double cy = Bounds.Height / 2;

        // 1. Dış Pembe-Mor Dönen Yay Halkası
        var outerBrush = new LinearGradientBrush
        {
            StartPoint = new RelativePoint(0, 0, RelativeUnit.Relative),
            EndPoint = new RelativePoint(1, 1, RelativeUnit.Relative),
            GradientStops =
            {
                new GradientStop(Color.Parse("#E040FB"), 0.0),
                new GradientStop(Color.Parse("#7C4DFF"), 1.0)
            }
        };
        var outerPen = new Pen(outerBrush, 4.5, lineCap: PenLineCap.Round);
        DrawArc(context, cx, cy, 94, _outerAngle, 130, outerPen);
        DrawArc(context, cx, cy, 94, _outerAngle + 180, 110, outerPen);

        // 2. İç Ters Yöne Dönen Kesik Çizgili Turkuaz Halka
        var innerPen = new Pen(
            new SolidColorBrush(Color.Parse("#00E5FF")),
            2.2,
            new DashStyle(new double[] { 4, 4 }, 0),
            PenLineCap.Round
        );
        DrawArc(context, cx, cy, 74, _innerAngle, 355, innerPen);

        // 3. Merkezdeki Nefes Alan (Pulse) Prizma Altıgen & Üçgen
        double scale = 1.0 + Math.Sin(_pulseTime) * 0.035;
        using (context.PushTransform(
            Matrix.CreateTranslation(-cx, -cy) *
            Matrix.CreateScale(scale, scale) *
            Matrix.CreateTranslation(cx, cy)))
        {
            // Turkuaz Altıgen Çerçeve
            var hexGeo = new StreamGeometry();
            using (var ctx = hexGeo.Open())
            {
                for (int i = 0; i < 6; i++)
                {
                    double rad = (Math.PI / 180) * (60 * i - 90);
                    var pt = new Point(cx + 46 * Math.Cos(rad), cy + 46 * Math.Sin(rad));
                    if (i == 0) ctx.BeginFigure(pt, false);
                    else ctx.LineTo(pt);
                }
                ctx.EndFigure(true);
            }
            context.DrawGeometry(null, new Pen(new SolidColorBrush(Color.Parse("#00E5FF")), 3.2), hexGeo);

            // Pembe-Mor Prizma Üçgeni
            var triGeo = new StreamGeometry();
            using (var ctx = triGeo.Open())
            {
                ctx.BeginFigure(new Point(cx, cy - 28), true);
                ctx.LineTo(new Point(cx + 28, cy + 20));
                ctx.LineTo(new Point(cx - 28, cy + 20));
                ctx.EndFigure(true);
            }
            context.DrawGeometry(outerBrush, new Pen(new SolidColorBrush(Color.Parse("#FF80FF")), 1.5), triGeo);

            // Giren ve Kırılan Işın Hüzmeleri
            context.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#00E5FF")), 2.5), new Point(cx - 52, cy + 2), new Point(cx - 14, cy - 2));
            context.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#00E5FF")), 2), new Point(cx + 14, cy - 4), new Point(cx + 52, cy - 10));
            context.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#E040FB")), 2), new Point(cx + 16, cy + 1), new Point(cx + 52, cy + 1));
            context.DrawLine(new Pen(new SolidColorBrush(Color.Parse("#FF4081")), 2), new Point(cx + 18, cy + 6), new Point(cx + 50, cy + 12));
        }
    }

    private static void DrawArc(DrawingContext context, double cx, double cy, double radius, double startAngleDeg, double sweepAngleDeg, Pen pen)
    {
        var geo = new StreamGeometry();
        using (var ctx = geo.Open())
        {
            int segments = 32;
            for (int i = 0; i <= segments; i++)
            {
                double deg = startAngleDeg + (sweepAngleDeg * i / segments);
                double rad = deg * Math.PI / 180.0;
                var pt = new Point(cx + radius * Math.Cos(rad), cy + radius * Math.Sin(rad));
                if (i == 0) ctx.BeginFigure(pt, false);
                else ctx.LineTo(pt);
            }
            ctx.EndFigure(false);
        }
        context.DrawGeometry(null, pen, geo);
    }
}
