using System.ComponentModel;
using System.Drawing.Drawing2D;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Controls;

public enum PillButtonVariant
{
    PrimaryDark,
    SecondaryLavender,
    OutlineWhite,
    Ghost,
    DangerGhost,
    NavActive,
    NavInactive
}

/// <summary>
/// Custom anti-aliased rounded pill button supporting Tally's dark, lavender, outline, and navigation variants.
/// </summary>
public class PillButton : Control, IButtonControl
{
    private PillButtonVariant _variant = PillButtonVariant.PrimaryDark;
    private int _cornerRadius = 14;
    private bool _isHovered;
    private bool _isPressed;
    private bool _isDefault;
    private ContentAlignment _textAlign = ContentAlignment.MiddleCenter;
    private int _horizontalPadding = 18;

    public PillButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor |
            ControlStyles.Selectable,
            true);

        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Font = TallyTheme.BodyBoldFont;
        Size = new Size(160, 44);
    }

    public DialogResult DialogResult { get; set; } = DialogResult.None;

    [DefaultValue(PillButtonVariant.PrimaryDark)]
    public PillButtonVariant Variant
    {
        get => _variant;
        set
        {
            _variant = value;
            Invalidate();
        }
    }

    [DefaultValue(14)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            _cornerRadius = Math.Max(0, value);
            Invalidate();
        }
    }

    [DefaultValue(ContentAlignment.MiddleCenter)]
    public ContentAlignment TextAlign
    {
        get => _textAlign;
        set
        {
            _textAlign = value;
            Invalidate();
        }
    }

    [DefaultValue(18)]
    public int HorizontalPadding
    {
        get => _horizontalPadding;
        set
        {
            _horizontalPadding = Math.Max(0, value);
            if (AutoSize)
            {
                AdjustSizeToContent();
            }
            Invalidate();
        }
    }

    public override Size GetPreferredSize(Size proposedSize)
    {
        Size textSize = TextRenderer.MeasureText(
            string.IsNullOrEmpty(Text) ? " " : Text,
            Font,
            Size.Empty,
            TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

        int width = Math.Max(MinimumSize.Width, textSize.Width + _horizontalPadding * 2 + 12);
        int height = Math.Max(MinimumSize.Height > 0 ? MinimumSize.Height : 42, textSize.Height + 20);
        return new Size(width, height);
    }

    private void AdjustSizeToContent()
    {
        if (AutoSize)
        {
            Size = GetPreferredSize(Size.Empty);
        }
    }

    public void NotifyDefault(bool value)
    {
        if (_isDefault != value)
        {
            _isDefault = value;
            Invalidate();
        }
    }

    public void PerformClick()
    {
        if (Enabled && CanSelect)
        {
            OnClick(EventArgs.Empty);
        }
    }

    protected override void OnClick(EventArgs e)
    {
        // Walk the parent chain manually — FindForm() can return null in some hosting
        // contexts (e.g. the button not yet fully sited), so fall back to a manual walk.
        if (DialogResult != DialogResult.None)
        {
            Control? current = Parent;
            while (current is not null)
            {
                if (current is Form parentForm)
                {
                    parentForm.DialogResult = DialogResult;
                    break;
                }
                current = current.Parent;
            }
        }

        base.OnClick(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        Cursor = Enabled ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _isHovered = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _isHovered = false;
        _isPressed = false;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button == MouseButtons.Left && Enabled)
        {
            _isPressed = true;
            Focus();
            Invalidate();
        }
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        if (_isPressed)
        {
            _isPressed = false;
            Invalidate();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if ((e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter) && Enabled)
        {
            e.Handled = true;
            PerformClick();
        }
    }

    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        AdjustSizeToContent();
        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        AdjustSizeToContent();
    }

    protected override void OnAutoSizeChanged(EventArgs e)
    {
        base.OnAutoSizeChanged(e);
        AdjustSizeToContent();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width <= 2 || Height <= 2)
        {
            return;
        }

        TallyTheme.ConfigureHighQualityGraphics(e.Graphics);

        (Color fill, Color border, Color text) = ResolveColors();

        Rectangle bounds = new(1, 1, Width - 3, Height - 3);
        using GraphicsPath path = TallyTheme.CreateRoundedRectPath(bounds, _cornerRadius);

        if (fill.A > 0)
        {
            using SolidBrush fillBrush = new(fill);
            e.Graphics.FillPath(fillBrush, path);
        }

        if (border.A > 0)
        {
            using Pen borderPen = new(border, Focused ? 1.5f : 1f);
            e.Graphics.DrawPath(borderPen, path);
        }

        Rectangle textRect = new(
            bounds.X + _horizontalPadding,
            bounds.Y,
            Math.Max(1, bounds.Width - _horizontalPadding * 2),
            bounds.Height);

        TextFormatFlags flags =
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.SingleLine |
            TextFormatFlags.NoPrefix;

        flags |= _textAlign switch
        {
            ContentAlignment.MiddleLeft or ContentAlignment.TopLeft or ContentAlignment.BottomLeft => TextFormatFlags.Left,
            ContentAlignment.MiddleRight or ContentAlignment.TopRight or ContentAlignment.BottomRight => TextFormatFlags.Right,
            _ => TextFormatFlags.HorizontalCenter
        };

        TextRenderer.DrawText(e.Graphics, Text, Font, textRect, text, flags);
    }

    private (Color Fill, Color Border, Color Text) ResolveColors()
    {
        if (!Enabled)
        {
            return (TallyTheme.LavenderSoft, TallyTheme.BorderSubtle, TallyTheme.InkTertiary);
        }

        return _variant switch
        {
            PillButtonVariant.PrimaryDark or PillButtonVariant.NavActive => (
                _isPressed ? TallyTheme.InkPressed : (_isHovered ? TallyTheme.InkHover : TallyTheme.InkPrimary),
                Focused ? TallyTheme.BorderFocus : Color.Transparent,
                Color.White
            ),
            PillButtonVariant.SecondaryLavender => (
                _isPressed ? TallyTheme.LavenderHover : (_isHovered ? TallyTheme.LavenderHover : TallyTheme.Lavender),
                Focused ? TallyTheme.BorderFocus : Color.Transparent,
                TallyTheme.InkPrimary
            ),
            PillButtonVariant.OutlineWhite => (
                _isPressed ? TallyTheme.LavenderSoft : (_isHovered ? TallyTheme.SurfaceHover : TallyTheme.Surface),
                Focused ? TallyTheme.BorderFocus : TallyTheme.BorderSubtle,
                TallyTheme.InkPrimary
            ),
            PillButtonVariant.NavInactive => (
                _isPressed ? TallyTheme.Lavender : (_isHovered ? Color.FromArgb(228, 220, 245) : Color.Transparent),
                Focused ? TallyTheme.BorderFocus : Color.Transparent,
                _isHovered ? TallyTheme.InkPrimary : TallyTheme.InkSecondary
            ),
            PillButtonVariant.DangerGhost => (
                _isPressed ? Color.FromArgb(248, 224, 228) : (_isHovered ? TallyTheme.ErrorSurface : Color.Transparent),
                _isHovered ? TallyTheme.ErrorBorder : Color.Transparent,
                TallyTheme.DangerText
            ),
            _ => (
                _isPressed ? TallyTheme.LavenderSoft : (_isHovered ? TallyTheme.SurfaceHover : Color.Transparent),
                Focused ? TallyTheme.BorderFocus : Color.Transparent,
                TallyTheme.InkSecondary
            )
        };
    }
}
