using System.Drawing.Drawing2D;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Controls;

/// <summary>
/// Clean, flicker-free contact row displaying name, phone number, optional email snippet, and selection state.
/// </summary>
public class ContactRowControl : Control
{
    private static readonly Font FavoriteIconFont = new("Segoe UI Symbol", 17f, FontStyle.Regular);
    private Contact _contact;
    private bool _isSelected;
    private bool _isHovered;
    private bool _showDivider;
    private readonly bool _showEmailHint;
    private int _nameHeight;
    private int _subHeight;

    public event EventHandler<Contact>? ContactSelected;
    public event EventHandler<Contact>? ContactDoubleClicked;
    public event EventHandler<Contact>? FavoriteToggled;

    public ContactRowControl(Contact contact, bool showEmailHint = false, bool showDivider = true)
    {
        _contact = contact;
        _showEmailHint = showEmailHint;
        _showDivider = showDivider;

        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.Selectable,
            true);

        Cursor = Cursors.Hand;
        Margin = new Padding(0);
        RecalculateHeight();
    }

    private void RecalculateHeight()
    {
        _nameHeight = TextRenderer.MeasureText("Ag", TallyTheme.BodyBoldFont).Height + 4;
        _subHeight = TextRenderer.MeasureText("Ag", TallyTheme.SmallFont).Height + 4;
        Height = Math.Max(68, 12 + _nameHeight + 2 + _subHeight + 12);
    }

    public Contact Contact
    {
        get => _contact;
        set
        {
            _contact = value;
            Invalidate();
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                Invalidate();
            }
        }
    }

    public bool ShowDivider
    {
        get => _showDivider;
        set
        {
            _showDivider = value;
            Invalidate();
        }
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
        Invalidate();
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (e.Button == MouseButtons.Left)
        {
            Focus();
            if (GetFavoriteIconBounds().Contains(e.Location))
            {
                FavoriteToggled?.Invoke(this, _contact);
                return;
            }

            ContactSelected?.Invoke(this, _contact);
        }
    }

    protected override void OnMouseDoubleClick(MouseEventArgs e)
    {
        base.OnMouseDoubleClick(e);
        if (e.Button == MouseButtons.Left)
        {
            ContactDoubleClicked?.Invoke(this, _contact);
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
        {
            e.Handled = true;
            ContactSelected?.Invoke(this, _contact);
        }
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        RecalculateHeight();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width <= 4 || Height <= 4)
        {
            return;
        }

        TallyTheme.ConfigureHighQualityGraphics(e.Graphics);

        Color bg = _isSelected
            ? TallyTheme.LavenderSelected
            : (_isHovered ? TallyTheme.SurfaceHover : TallyTheme.Surface);

        Rectangle pillBounds = new(2, 2, Width - 4, Height - 4);
        using GraphicsPath path = TallyTheme.CreateRoundedRectPath(pillBounds, 12);
        using SolidBrush bgBrush = new(bg);
        e.Graphics.FillPath(bgBrush, path);

        if (_isSelected)
        {
            using Pen borderPen = new(TallyTheme.LavenderHover, 1f);
            e.Graphics.DrawPath(borderPen, path);

            Rectangle accentBar = new(pillBounds.X + 4, pillBounds.Y + 12, 4, pillBounds.Height - 24);
            using GraphicsPath barPath = TallyTheme.CreateRoundedRectPath(accentBar, 2);
            using SolidBrush barBrush = new(TallyTheme.InkPrimary);
            e.Graphics.FillPath(barBrush, barPath);
        }
        else if (_showDivider)
        {
            using Pen dividerPen = new(TallyTheme.Divider, 1f);
            e.Graphics.DrawLine(dividerPen, 16, Height - 1, Width - 16, Height - 1);
        }

        int textLeft = _isSelected ? 20 : 16;
        int chevronWidth = 24;
        int textWidth = Math.Max(40, Width - textLeft - 72);

        int totalTextHeight = _nameHeight + 2 + _subHeight;
        int startY = Math.Max(8, (Height - totalTextHeight) / 2);

        Rectangle nameRect = new(textLeft, startY, textWidth, _nameHeight);
        TextRenderer.DrawText(
            e.Graphics,
            _contact.FullName,
            TallyTheme.BodyBoldFont,
            nameRect,
            TallyTheme.InkPrimary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

        string subtitle = _showEmailHint && !string.IsNullOrWhiteSpace(_contact.Email)
            ? $"{_contact.PhoneNumber}  ·  {_contact.Email}"
            : _contact.PhoneNumber;

        Rectangle subRect = new(textLeft, startY + _nameHeight + 2, textWidth, _subHeight);
        TextRenderer.DrawText(
            e.Graphics,
            subtitle,
            TallyTheme.SmallFont,
            subRect,
            TallyTheme.InkSecondary,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

        Rectangle favoriteRect = GetFavoriteIconBounds();
        TextRenderer.DrawText(
            e.Graphics,
            _contact.IsFavorite ? "★" : "☆",
            FavoriteIconFont,
            favoriteRect,
            _contact.IsFavorite ? TallyTheme.LavenderHover : (_isHovered ? TallyTheme.InkSecondary : TallyTheme.InkTertiary),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

        Rectangle chevronRect = new(Width - chevronWidth - 8, 0, chevronWidth, Height);
        TextRenderer.DrawText(
            e.Graphics,
            "›",
            TallyTheme.SectionTitleFont,
            chevronRect,
            _isSelected || _isHovered ? TallyTheme.InkPrimary : TallyTheme.InkTertiary,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private Rectangle GetFavoriteIconBounds() => new(Math.Max(0, Width - 64), 0, 30, Height);
}
