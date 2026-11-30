using DigitalContactBook.BusinessLogic;
using DigitalContactBook.Controls;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Forms;

/// <summary>
/// Modal dialog for adding a new contact or editing an existing contact record.
/// </summary>
public class ContactEditorForm : Form
{
    private readonly ContactManager _manager;
    private readonly Contact? _existingContact;

    private readonly RoundedPanel _errorBanner = new();
    private readonly Label _errorLabel = new();

<<<<<<< HEAD
    private readonly RoundedTextBox _fullNameInput = new();
=======
    private readonly RoundedTextBox _firstNameInput = new();
    private readonly RoundedTextBox _lastNameInput = new();
    private readonly ComboBox _genderInput = new();
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
    private readonly RoundedTextBox _phoneInput = new();
    private readonly ComboBox _countryCodeInput = new();
    private readonly RoundedTextBox _emailInput = new();
    private readonly RoundedTextBox _addressInput = new();
    private readonly RoundedTextBox _notesInput = new();

    private readonly PillButton _saveButton = new();
    private readonly PillButton _cancelButton = new();

    public Contact? SavedContact { get; private set; }

    public ContactEditorForm(ContactManager manager, Contact? existingContact = null)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _existingContact = existingContact?.Clone();

        InitializeComponent();
        PopulateExistingValues();
    }

    private bool IsEditMode => _existingContact is not null;

    private void InitializeComponent()
    {
        Text = IsEditMode ? "Edit Record — Tally" : "New Record — Tally";
        Icon = TallyAssets.AppIcon;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
<<<<<<< HEAD
        ClientSize = new Size(580, 740);
=======
        ClientSize = new Size(580, 790);
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
        BackColor = TallyTheme.Canvas;
        Font = TallyTheme.BodyFont;
        KeyPreview = true;

        const int contentWidth = 512;

        FlowLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(28, 22, 28, 22),
            BackColor = TallyTheme.Canvas
        };
        Controls.Add(root);

        // Top bar: Eyebrow + Cancel link
        TableLayoutPanel topBar = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = contentWidth,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 4)
        };
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Label eyebrowLabel = TallyAssets.CreateWrappedLabel(
            IsEditMode ? "EDIT RECORD" : "NEW RECORD",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0));
        eyebrowLabel.Anchor = AnchorStyles.Left;

        LinkLabel topCancelLink = new()
        {
            Text = "Cancel",
            Font = TallyTheme.SmallBoldFont,
            LinkColor = TallyTheme.InkSecondary,
            ActiveLinkColor = TallyTheme.InkPrimary,
            VisitedLinkColor = TallyTheme.InkSecondary,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            UseMnemonic = false,
            Anchor = AnchorStyles.Right
        };
        topCancelLink.LinkClicked += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        topBar.Controls.Add(eyebrowLabel, 0, 0);
        topBar.Controls.Add(topCancelLink, 1, 0);

        // Title
        Label titleLabel = TallyAssets.CreateWrappedLabel(
            IsEditMode ? "Keep the details current." : "A new connection.",
            TallyTheme.PageTitleFont,
            TallyTheme.InkPrimary,
            maxWidth: contentWidth,
            padding: new Padding(0, 0, 0, 10));

        // Error banner (hidden initially)
        _errorBanner.CornerRadius = 12;
        _errorBanner.FillColor = TallyTheme.ErrorSurface;
        _errorBanner.BorderColor = TallyTheme.ErrorBorder;
        _errorBanner.BorderThickness = 1f;
        _errorBanner.AutoSize = true;
        _errorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _errorBanner.Width = contentWidth;
        _errorBanner.Padding = new Padding(14, 10, 14, 10);
        _errorBanner.Margin = new Padding(0, 0, 0, 12);
        _errorBanner.Visible = false;

        _errorLabel.Font = TallyTheme.SmallBoldFont;
        _errorLabel.ForeColor = TallyTheme.ErrorInk;
        _errorLabel.AutoSize = true;
        _errorLabel.UseMnemonic = false;
        _errorLabel.MaximumSize = new Size(contentWidth - 32, 0);
        _errorBanner.Controls.Add(_errorLabel);

        root.Controls.Add(topBar);
        root.Controls.Add(titleLabel);
        root.Controls.Add(_errorBanner);

        // Form fields
<<<<<<< HEAD
        AddFieldGroup(root, contentWidth, "Full name", true, _fullNameInput, "e.g. Zuri Adeyemi", 44);
=======
        AddFieldGroup(root, contentWidth, "First name", true, _firstNameInput, "e.g. Zuri", 44);
        AddFieldGroup(root, contentWidth, "Last name", true, _lastNameInput, "e.g. Adeyemi", 44);
        AddGenderFieldGroup(root, contentWidth);
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
        AddPhoneFieldGroup(root, contentWidth);
        AddFieldGroup(root, contentWidth, "Email", false, _emailInput, "e.g. zuri.adeyemi@example.com", 44);
        AddFieldGroup(root, contentWidth, "Address", false, _addressInput, "e.g. Wuse 2, Abuja, Nigeria", 44);
        _notesInput.Multiline = true;
        AddFieldGroup(root, contentWidth, "Notes", false, _notesInput, "Met at the community design workshop.", 88);

        // Footer actions
        FlowLayoutPanel buttonRow = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 10, 0, 8)
        };

        _saveButton.Text = IsEditMode ? "Save changes" : "Save record";
        _saveButton.Variant = PillButtonVariant.PrimaryDark;
        _saveButton.CornerRadius = 16;
        _saveButton.Size = new Size(346, 46);
        _saveButton.Margin = new Padding(0, 0, 12, 0);
        _saveButton.Click += OnSaveClicked;

        _cancelButton.Text = "Cancel";
        _cancelButton.Variant = PillButtonVariant.OutlineWhite;
        _cancelButton.CornerRadius = 16;
        _cancelButton.Size = new Size(154, 46);
        _cancelButton.DialogResult = DialogResult.Cancel;

        buttonRow.Controls.Add(_saveButton);
        buttonRow.Controls.Add(_cancelButton);

        Label privacyCaption = new()
        {
            Text = "Saved on this device only",
            Font = TallyTheme.SmallFont,
            ForeColor = TallyTheme.InkSecondary,
            UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(contentWidth, 24)
        };

        root.Controls.Add(buttonRow);
        root.Controls.Add(privacyCaption);

        AcceptButton = _saveButton;
        CancelButton = _cancelButton;

<<<<<<< HEAD
        _fullNameInput.TextValueChanged += (_, _) => ClearFieldError(_fullNameInput);
=======
        _firstNameInput.TextValueChanged += (_, _) => ClearFieldError(_firstNameInput);
        _lastNameInput.TextValueChanged += (_, _) => ClearFieldError(_lastNameInput);
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
        _phoneInput.TextValueChanged += (_, _) => ClearFieldError(_phoneInput);
        _emailInput.TextValueChanged += (_, _) => ClearFieldError(_emailInput);

        Shown += (_, _) =>
        {
            // Ensure dialog fits preferred content height at current DPI without clipping
            int desiredHeight = Math.Min(Screen.FromControl(this).WorkingArea.Height - 60, root.PreferredSize.Height + 16);
            if (desiredHeight > ClientSize.Height)
            {
                ClientSize = new Size(ClientSize.Width, desiredHeight);
            }
<<<<<<< HEAD
            _fullNameInput.FocusInput();
        };
    }

=======
            _firstNameInput.FocusInput();
        };
    }

    private void AddGenderFieldGroup(FlowLayoutPanel container, int width)
    {
        Label label = TallyAssets.CreateWrappedLabel(
            "Gender", TallyTheme.SmallBoldFont, TallyTheme.InkPrimary,
            padding: new Padding(2, 0, 0, 4));
        label.AutoSize = true;
        _genderInput.DropDownStyle = ComboBoxStyle.DropDownList;
        _genderInput.Font = TallyTheme.BodyFont;
        _genderInput.ForeColor = TallyTheme.InkPrimary;
        _genderInput.BackColor = TallyTheme.Surface;
        _genderInput.FlatStyle = FlatStyle.Flat;
        _genderInput.Size = new Size(width, 42);
        _genderInput.Margin = new Padding(0, 0, 0, 12);
        _genderInput.Items.AddRange(new object[] { "Select gender", "Female", "Male", "Non-binary", "Prefer not to say" });
        _genderInput.SelectedIndex = 0;
        container.Controls.Add(label);
        container.Controls.Add(_genderInput);
    }

>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
    private void AddPhoneFieldGroup(FlowLayoutPanel container, int width)
    {
        TableLayoutPanel labelRow = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = width,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 4)
        };
        labelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        labelRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        labelRow.Controls.Add(TallyAssets.CreateWrappedLabel(
            "Phone number", TallyTheme.SmallBoldFont, TallyTheme.InkPrimary,
            padding: new Padding(2, 0, 0, 0)), 0, 0);
        labelRow.Controls.Add(TallyAssets.CreateWrappedLabel(
            "Required", TallyTheme.SmallFont, TallyTheme.InkSecondary,
            padding: new Padding(0)), 1, 0);

        _countryCodeInput.DropDownStyle = ComboBoxStyle.DropDownList;
        _countryCodeInput.Font = TallyTheme.BodyFont;
        _countryCodeInput.ForeColor = TallyTheme.InkPrimary;
        _countryCodeInput.BackColor = TallyTheme.Surface;
        _countryCodeInput.FlatStyle = FlatStyle.Flat;
        _countryCodeInput.IntegralHeight = false;
        _countryCodeInput.DropDownHeight = 320;
        _countryCodeInput.Width = 190;
        _countryCodeInput.Height = 44;
        _countryCodeInput.Margin = new Padding(0, 0, 10, 12);
        _countryCodeInput.Items.Add("Select country code");
        foreach (CountryCode country in CountryCode.All)
        {
            _countryCodeInput.Items.Add(country.DropdownLabel);
        }
        _countryCodeInput.SelectedIndex = 0;
        _countryCodeInput.SelectedIndexChanged += (_, _) =>
        {
            _phoneInput.Enabled = _countryCodeInput.SelectedIndex > 0;
            if (_countryCodeInput.SelectedIndex > 0)
            {
                ClearFieldError(_phoneInput);
            }
        };

        _phoneInput.PlaceholderText = "Enter phone number";
        _phoneInput.Enabled = false;
        _phoneInput.Size = new Size(width - _countryCodeInput.Width - 10, 44);
        _phoneInput.Margin = new Padding(0, 0, 0, 12);

        FlowLayoutPanel phoneRow = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Width = width,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        phoneRow.Controls.Add(_countryCodeInput);
        phoneRow.Controls.Add(_phoneInput);
        container.Controls.Add(labelRow);
        container.Controls.Add(phoneRow);
    }

    private static void AddFieldGroup(
        FlowLayoutPanel container,
        int width,
        string labelText,
        bool isRequired,
        RoundedTextBox input,
        string placeholder,
        int inputHeight)
    {
        TableLayoutPanel labelRow = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = width,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 4)
        };
        labelRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        labelRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Label fieldLabel = TallyAssets.CreateWrappedLabel(
            labelText,
            TallyTheme.SmallBoldFont,
            TallyTheme.InkPrimary,
            padding: new Padding(2, 0, 0, 0));
        fieldLabel.Anchor = AnchorStyles.Left;

        Label badgeLabel = TallyAssets.CreateWrappedLabel(
            isRequired ? "Required" : "Optional",
            TallyTheme.SmallFont,
            isRequired ? TallyTheme.InkSecondary : TallyTheme.InkTertiary,
            padding: new Padding(0));
        badgeLabel.Anchor = AnchorStyles.Right;

        labelRow.Controls.Add(fieldLabel, 0, 0);
        labelRow.Controls.Add(badgeLabel, 1, 0);

        input.PlaceholderText = placeholder;
        input.Size = new Size(width, inputHeight);
        input.Margin = new Padding(0, 0, 0, 12);

        container.Controls.Add(labelRow);
        container.Controls.Add(input);
    }

    private void PopulateExistingValues()
    {
        if (_existingContact is null)
        {
            return;
        }

<<<<<<< HEAD
        _fullNameInput.TextValue = _existingContact.FullName;
=======
        _firstNameInput.TextValue = _existingContact.FirstName;
        _lastNameInput.TextValue = _existingContact.LastName;
        _genderInput.SelectedIndex = string.IsNullOrWhiteSpace(_existingContact.Gender)
            ? 0
            : _genderInput.Items.IndexOf(_existingContact.Gender);
        if (_genderInput.SelectedIndex < 0) _genderInput.SelectedIndex = 0;
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
        CountryCode? matchedCountry = CountryCode.All
            .OrderByDescending(c => c.Dial.Length)
            .FirstOrDefault(c => _existingContact.PhoneNumber.StartsWith(c.Dial, StringComparison.Ordinal));
        if (matchedCountry is not null)
        {
            _countryCodeInput.SelectedItem = matchedCountry.DropdownLabel;
            _phoneInput.TextValue = _existingContact.PhoneNumber[matchedCountry.Dial.Length..].TrimStart();
        }
        else
        {
            _phoneInput.TextValue = _existingContact.PhoneNumber;
        }
        _emailInput.TextValue = _existingContact.Email;
        _addressInput.TextValue = _existingContact.Address;
        _notesInput.TextValue = _existingContact.Notes;
    }

    private void ClearFieldError(RoundedTextBox input)
    {
        input.SetErrorState(false);
        if (_errorBanner.Visible)
        {
            _errorBanner.Visible = false;
        }
    }

    private void OnSaveClicked(object? sender, EventArgs e)
    {
<<<<<<< HEAD
        _fullNameInput.SetErrorState(false);
=======
        _firstNameInput.SetErrorState(false);
        _lastNameInput.SetErrorState(false);
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
        _phoneInput.SetErrorState(false);
        _emailInput.SetErrorState(false);

        if (_countryCodeInput.SelectedIndex <= 0)
        {
            _errorLabel.Text = "Select a country code before entering the phone number.";
            _errorBanner.Visible = true;
            _phoneInput.SetErrorState(true);
            _countryCodeInput.Focus();
            return;
        }

        CountryCode selectedCountry = CountryCode.All[_countryCodeInput.SelectedIndex - 1];

        Contact candidate = new()
        {
            Id = _existingContact?.Id ?? Guid.NewGuid(),
<<<<<<< HEAD
            FullName = _fullNameInput.TextValue,
=======
            FirstName = _firstNameInput.TextValue.Trim(),
            LastName = _lastNameInput.TextValue.Trim(),
            Gender = _genderInput.SelectedIndex > 0 ? _genderInput.SelectedItem?.ToString() ?? string.Empty : string.Empty,
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
            PhoneNumber = $"{selectedCountry.Dial} {_phoneInput.TextValue.Trim()}",
            Email = _emailInput.TextValue,
            Address = _addressInput.TextValue,
            Notes = _notesInput.TextValue
        };

        ContactValidationResult result;
        if (IsEditMode)
        {
            result = _manager.UpdateContact(candidate);
            if (result.IsValid)
            {
                SavedContact = _manager.GetContactById(candidate.Id);
            }
        }
        else
        {
            result = _manager.AddContact(candidate, out Contact? created);
            SavedContact = created;
        }

        if (!result.IsValid)
        {
            ShowValidationError(result);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private void ShowValidationError(ContactValidationResult result)
    {
        _errorLabel.Text = result.ErrorMessage;
        _errorBanner.Visible = true;

        switch (result.FieldName)
        {
<<<<<<< HEAD
            case nameof(Contact.FullName):
                _fullNameInput.SetErrorState(true);
                _fullNameInput.FocusInput();
=======
            case nameof(Contact.FirstName):
                _firstNameInput.SetErrorState(true);
                _firstNameInput.FocusInput();
                break;
            case nameof(Contact.LastName):
                _lastNameInput.SetErrorState(true);
                _lastNameInput.FocusInput();
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
                break;
            case nameof(Contact.PhoneNumber):
                _phoneInput.SetErrorState(true);
                _phoneInput.FocusInput();
                break;
            case nameof(Contact.Email):
                _emailInput.SetErrorState(true);
                _emailInput.FocusInput();
                break;
        }
    }
}
