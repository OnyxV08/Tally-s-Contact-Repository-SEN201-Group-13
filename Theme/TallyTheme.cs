using System.Drawing.Drawing2D;

namespace DigitalContactBook.Theme;

/// <summary>
/// Visual design tokens, typography, and GDI+ geometry helpers for Tally's desktop UI.
/// </summary>
public static class TallyTheme
{
    // Core Surfaces
    public static readonly Color Canvas = ColorTranslator.FromHtml("#FAF9F7");
    public static readonly Color Surface = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color SurfaceHover = ColorTranslator.FromHtml("#F5F2FA");
    public static readonly Color SidebarSurface = ColorTranslator.FromHtml("#EFEAF9");

    // Signature Lavender Accents
    public static readonly Color Lavender = ColorTranslator.FromHtml("#DFD3F6");
    public static readonly Color LavenderHover = ColorTranslator.FromHtml("#D3C3F2");
    public static readonly Color LavenderSoft = ColorTranslator.FromHtml("#EFEAF9");
    public static readonly Color LavenderSelected = ColorTranslator.FromHtml("#EAE2FA");

    // Ink / Typography
    public static readonly Color InkPrimary = ColorTranslator.FromHtml("#201E24");
    public static readonly Color InkHover = ColorTranslator.FromHtml("#35313D");
    public static readonly Color InkPressed = ColorTranslator.FromHtml("#141217");
    public static readonly Color InkSecondary = ColorTranslator.FromHtml("#6E6978");
    public static readonly Color InkTertiary = ColorTranslator.FromHtml("#9B95A6");

    // Borders & Dividers
    public static readonly Color BorderSubtle = ColorTranslator.FromHtml("#E8E3F0");
    public static readonly Color BorderFocus = ColorTranslator.FromHtml("#9E85D6");
    public static readonly Color Divider = ColorTranslator.FromHtml("#ECE8F2");

    // Semantic / Feedback
    public static readonly Color ToastBackground = ColorTranslator.FromHtml("#201E24");
    public static readonly Color ToastForeground = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color ErrorSurface = ColorTranslator.FromHtml("#FDF1F3");
    public static readonly Color ErrorBorder = ColorTranslator.FromHtml("#E7B9C1");
    public static readonly Color ErrorInk = ColorTranslator.FromHtml("#9B2538");
    public static readonly Color DangerText = ColorTranslator.FromHtml("#7C2031");

    private static readonly string DisplayFamily = ResolveFontFamily("Segoe UI Variable Display", "Segoe UI");
    private static readonly string TextFamily = ResolveFontFamily("Segoe UI Variable Text", "Segoe UI");

    public static Font WordmarkFont { get; } = new(DisplayFamily, 25f, FontStyle.Bold);
    public static Font StatHugeFont { get; } = new(DisplayFamily, 36f, FontStyle.Bold);
    public static Font HeroTitleFont { get; } = new(DisplayFamily, 24f, FontStyle.Bold);
    public static Font PageTitleFont { get; } = new(DisplayFamily, 20f, FontStyle.Bold);
    public static Font SectionTitleFont { get; } = new(DisplayFamily, 13.5f, FontStyle.Bold);
    public static Font CardTitleFont { get; } = new(DisplayFamily, 11.5f, FontStyle.Bold);
    public static Font BodyFont { get; } = new(TextFamily, 10f, FontStyle.Regular);
    public static Font BodyBoldFont { get; } = new(TextFamily, 10f, FontStyle.Bold);
    public static Font SmallFont { get; } = new(TextFamily, 9f, FontStyle.Regular);
    public static Font SmallBoldFont { get; } = new(TextFamily, 9f, FontStyle.Bold);
    public static Font EyebrowFont { get; } = new(TextFamily, 7.75f, FontStyle.Bold);

    private static string ResolveFontFamily(string preferred, string fallback)
    {
        try
        {
            using FontFamily test = new(preferred);
            return test.Name;
        }
        catch
        {
            return fallback;
        }
    }

    public static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
    {
        GraphicsPath path = new();
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return path;
        }

        int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        if (diameter <= 1)
        {
            path.AddRectangle(bounds);
            return path;
        }

        Rectangle arc = new(bounds.Location, new Size(diameter, diameter));

        // Top-left
        path.AddArc(arc, 180, 90);

        // Top-right
        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);

        // Bottom-right
        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);

        // Bottom-left
        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }

    public static void ConfigureHighQualityGraphics(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
    }
}
