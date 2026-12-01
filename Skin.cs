using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.LogicalTree;
using Avalonia.Media;

namespace Spider;

// 皮肤：运行时给宠物视图里的所有图形重新着色。原始画刷第一次着色时记下来，选“默认”时还原
public static class Skin
{
    sealed class Orig { public IBrush? Fill, Stroke; }
    static readonly ConditionalWeakTable<Shape, Orig> Saved = new();

    static double? HueOf(string skin) => skin switch
    {
        "red" => 0,
        "gold" => 42,
        "green" => 120,
        "blue" => 215,
        "purple" => 280,
        _ => null,
    };

    public static void Apply(Control root, string skin)
    {
        double? hue = HueOf(skin);
        foreach (var sh in root.GetLogicalDescendants().OfType<Shape>())
        {
            if (!Saved.TryGetValue(sh, out var o)) Saved.Add(sh, o = new Orig { Fill = sh.Fill, Stroke = sh.Stroke });
            if (hue == null)
            {
                if (o.Fill == null) sh.ClearValue(Shape.FillProperty); else sh.Fill = o.Fill;
                if (o.Stroke == null) sh.ClearValue(Shape.StrokeProperty); else sh.Stroke = o.Stroke;
            }
            else
            {
                sh.Fill = Map(o.Fill, hue.Value);
                sh.Stroke = Map(o.Stroke, hue.Value);
            }
        }
    }

    static IBrush? Map(IBrush? b, double hue)
    {
        switch (b)
        {
            case IRadialGradientBrush g:
                var n = new RadialGradientBrush
                {
                    Center = g.Center, GradientOrigin = g.GradientOrigin,
                    RadiusX = g.RadiusX, RadiusY = g.RadiusY, Opacity = g.Opacity,
                };
                foreach (var st in g.GradientStops) n.GradientStops.Add(new GradientStop(Tint(st.Color, hue), st.Offset));
                return n;
            case ISolidColorBrush s:
                return new SolidColorBrush(Tint(s.Color, hue), s.Opacity);
            default:
                return b;
        }
    }

    // 近黑色（眼睛、轮廓）和近白色（斑点）保持不变；其余换成目标色相，暗色同时提亮并补足饱和度
    static Color Tint(Color c, double hue)
    {
        double r = c.R / 255.0, g = c.G / 255.0, b = c.B / 255.0;
        double max = Math.Max(r, Math.Max(g, b)), min = Math.Min(r, Math.Min(g, b));
        double v = max, s = max <= 0 ? 0 : (max - min) / max;
        if (v < 0.06 || (v > 0.8 && s < 0.2)) return c;
        double nv = v < 0.5 ? Math.Min(1, v * 3.2 + 0.12) : v;
        double ns = Math.Max(s, 0.65);
        return FromHsv(hue, ns, nv, c.A);
    }

    static Color FromHsv(double h, double s, double v, byte a)
    {
        double hh = (h % 360) / 60, f = hh - Math.Floor(hh);
        double p = v * (1 - s), q = v * (1 - s * f), t = v * (1 - s * (1 - f));
        (double r, double g, double b) = ((int)Math.Floor(hh) % 6) switch
        {
            0 => (v, t, p), 1 => (q, v, p), 2 => (p, v, t),
            3 => (p, q, v), 4 => (t, p, v), _ => (v, p, q),
        };
        return Color.FromArgb(a, (byte)Math.Round(r * 255), (byte)Math.Round(g * 255), (byte)Math.Round(b * 255));
    }
}
