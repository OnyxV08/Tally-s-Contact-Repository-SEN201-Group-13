using System.ComponentModel;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Controls;

/// <summary>
/// A rounded white input field wrapping a native WinForms TextBox, with optional search icon and inline clear button.
/// </summary>
public class RoundedTextBox : RoundedPanel
{
    private readonly TextBox _innerTextBox;
    private readonly Label _searchIconLabel;
    private readonly Label _clearButtonLabel;
    private bool _showSearchIcon;
    private bool _showClearButton;

    public event EventHandler? TextValueChanged;
    public event EventHandler? ClearClicked;

    public RoundedTextBox()
    {
        CornerRadius = 12;
        FillColor = TallyTheme.Surface;
        BorderColor = TallyTheme.BorderSubtle;
        BorderThickness = 1f;
        Padding = new Padding(14, 9, 14, 9);
        Height = 42;
        Cursor = Cursors.IBeam;

        _searchIconLabel = new Label
        {
            Text = "🔍",
            Font = new Font("Segoe UI Emoji", 9.5f, FontStyle.Regular),
            ForeColor = TallyTheme.InkSecondary,
            AutoSize = false,
            Size = new Size(24, 24),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Left,
            Visible = false,
            BackColor = Color.Transparent,
            Cursor = Cursors.IBeam
        };

        _clearButtonLabel = new Label
        {
            Text = "✕",
            Font = TallyTheme.SmallBoldFont,
            ForeColor = TallyTheme.InkSecondary,
            AutoSize = false,
            Size = new Size(24, 24),
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Right,
            Visible = false,
            BackColor = Color.Transparent,
            Cursor = Cursors.Hand
        };

        _innerTextBox = new TextBox
        {
            BorderStyle = BorderStyle.None,
            BackColor = TallyTheme.Surface,
            ForeColor = TallyTheme.InkPrimary,
            Font = TallyTheme.BodyFont,
            Dock = DockStyle.Fill
        };

        _innerTextBox.TextChanged += (_, _) =>
        {
            UpdateClearButtonVisibility();
            TextValueChanged?.Invoke(this, EventArgs.Empty);
        };

        _innerTextBox.GotFocus += (_, _) =>
        {
            BorderColor = TallyTheme.BorderFocus;
            BorderThickness = 1.5f;
        };

        _innerTextBox.LostFocus += (_, _) =>
        {
            BorderColor = TallyTheme.BorderSubtle;
            BorderThickness = 1f;
        };

        _innerTextBox.KeyDown += (_, e) => OnKeyDown(e);

        _clearButtonLabel.Click += (_, _) =>
        {
            Clear();
            FocusInput();
            ClearClicked?.Invoke(this, EventArgs.Empty);
        };

        _clearButtonLabel.MouseEnter += (_, _) => _clearButtonLabel.ForeColor = TallyTheme.InkPrimary;
        _clearButtonLabel.MouseLeave += (_, _) => _clearButtonLabel.ForeColor = TallyTheme.InkSecondary;

        Click += (_, _) => FocusInput();
        _searchIconLabel.Click += (_, _) => FocusInput();

        Controls.Add(_innerTextBox);
        Controls.Add(_clearButtonLabel);
        Controls.Add(_searchIconLabel);
    }

    [DefaultValue("")]
    public string TextValue
    {
        get => _innerTextBox.Text;
        set => _innerTextBox.Text = value ?? string.Empty;
    }

    [DefaultValue("")]
    public string PlaceholderText
    {
        get => _innerTextBox.PlaceholderText;
        set => _innerTextBox.PlaceholderText = value ?? string.Empty;
    }

    [DefaultValue(false)]
    public bool Multiline
    {
        get => _innerTextBox.Multiline;
        set
        {
            _innerTextBox.Multiline = value;
            _innerTextBox.AcceptsReturn = value;
            _innerTextBox.ScrollBars = value ? ScrollBars.Vertical : ScrollBars.None;
            if (value)
            {
                Padding = new Padding(14, 10, 14, 10);
            }
        }
    }

    [DefaultValue(false)]
    public bool ShowSearchIcon
    {
        get => _showSearchIcon;
        set
        {
            _showSearchIcon = value;
            _searchIconLabel.Visible = value;
        }
    }

    [DefaultValue(false)]
    public bool ShowClearButton
    {
        get => _showClearButton;
        set
        {
            _showClearButton = value;
            UpdateClearButtonVisibility();
        }
    }

    public int MaxLength
    {
        get => _innerTextBox.MaxLength;
        set => _innerTextBox.MaxLength = value;
    }

    public void FocusInput()
    {
        _innerTextBox.Focus();
        _innerTextBox.SelectionStart = _innerTextBox.TextLength;
    }

    public void Clear()
    {
        _innerTextBox.Clear();
    }

    public void SetErrorState(bool hasError)
    {
        if (hasError)
        {
            BorderColor = TallyTheme.ErrorInk;
            BorderThickness = 1.5f;
        }
        else
        {
            BorderColor = _innerTextBox.Focused ? TallyTheme.BorderFocus : TallyTheme.BorderSubtle;
            BorderThickness = _innerTextBox.Focused ? 1.5f : 1f;
        }
    }

    private void UpdateClearButtonVisibility()
    {
        _clearButtonLabel.Visible = _showClearButton && !string.IsNullOrEmpty(_innerTextBox.Text);
    }
}
