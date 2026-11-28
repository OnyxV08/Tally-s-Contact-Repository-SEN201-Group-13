using System.ComponentModel;
using System.Drawing.Drawing2D;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Controls;

/// <summary>
/// A flicker-free rounded container panel matching Tally's soft card aesthetic.
/// </summary>
public class RoundedPanel : Panel
{
    private int _cornerRadius = 18;
    private Color _fillColor = TallyTheme.Surface;
    private Color _borderColor = TallyTheme.BorderSubtle;
    private float _borderThickness = 1f;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
    }

    [DefaultValue(18)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(0, value);
            Invalidate();
        }
    }

    public Color FillColor
    {
        get => _fillColor;
        set
        {
            _fillColor = value;
            Invalidate();
        }
    }

    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            _borderColor = value;
            Invalidate();
        }
    }

    [DefaultValue(1f)]
    public float BorderThickness
    {
        get => _borderThickness;
        set
        {
            _borderThickness = Math.Max(0f, value);
            Invalidate();
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);

        if (Width <= 1 || Height <= 1)
        {
            return;
        }

        TallyTheme.ConfigureHighQualityGraphics(e.Graphics);

        int inset = _borderThickness > 0 ? 1 : 0;
        Rectangle rect = new(inset, inset, Width - 1 - inset * 2, Height - 1 - inset * 2);
        if (rect.Width <= 0 || rect.Height <= 0)
        {
            return;
        }

        using GraphicsPath path = TallyTheme.CreateRoundedRectPath(rect, _cornerRadius);
        using SolidBrush brush = new(_fillColor);
        e.Graphics.FillPath(brush, path);

        if (_borderThickness > 0 && _borderColor.A > 0)
        {
            using Pen pen = new(_borderColor, _borderThickness);
            e.Graphics.DrawPath(pen, path);
        }
    }
}
