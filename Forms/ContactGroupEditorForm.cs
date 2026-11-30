using DigitalContactBook.BusinessLogic;
using DigitalContactBook.Controls;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Forms;

/// <summary>
/// Dialog for naming a contact group and choosing which contacts belong to it.
/// </summary>
public class ContactGroupEditorForm : Form
{
    private readonly ContactManager _contactManager;
    private readonly ContactGroupManager _groupManager;
    private readonly ContactGroup? _existingGroup;
    private readonly HashSet<Guid> _selectedContactIds = new();

    private readonly RoundedTextBox _nameInput = new();
    private readonly RoundedTextBox _searchInput = new();
    private readonly CheckedListBox _contactsList = new();
    private readonly Label _selectionCountLabel = new();
    private readonly Label _errorLabel = new();
    private readonly RoundedPanel _errorBanner = new();

    public ContactGroup? SavedGroup { get; private set; }

    public ContactGroupEditorForm(
        ContactManager contactManager,
        ContactGroupManager groupManager,
        ContactGroup? existingGroup = null)
    {
        _contactManager = contactManager ?? throw new ArgumentNullException(nameof(contactManager));
        _groupManager = groupManager ?? throw new ArgumentNullException(nameof(groupManager));
        _existingGroup = existingGroup?.Clone();
        if (_existingGroup is not null)
        {
            _selectedContactIds.UnionWith(_existingGroup.ContactIds);
        }

        InitializeComponent();
        RenderContactChoices();
    }

    private bool IsEditMode => _existingGroup is not null;

    private void InitializeComponent()
    {
        Text = IsEditMode ? "Edit Group — Tally" : "New Group — Tally";
        Icon = TallyAssets.AppIcon;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(520, 650);
        MinimumSize = new Size(520, 580);
        MaximumSize = new Size(520, 760);
        BackColor = TallyTheme.Canvas;
        Font = TallyTheme.BodyFont;
        KeyPreview = true;

        FlowLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(26, 22, 26, 20),
            BackColor = TallyTheme.Canvas
        };
        Controls.Add(root);

        Label eyebrow = TallyAssets.CreateWrappedLabel(
            IsEditMode ? "EDIT GROUP" : "NEW GROUP",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 0, 0, 4));

        Label title = TallyAssets.CreateWrappedLabel(
            IsEditMode ? "Shape your circle." : "Bring people together.",
            TallyTheme.PageTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 14));

        Label nameCaption = TallyAssets.CreateWrappedLabel(
            "Group name",
            TallyTheme.SmallBoldFont,
            TallyTheme.InkPrimary,
            padding: new Padding(2, 0, 0, 5));

        _nameInput.PlaceholderText = "e.g. Family, Work, Study group";
        _nameInput.Size = new Size(452, 44);
        _nameInput.MaxLength = 60;
        _nameInput.TextValue = _existingGroup?.Name ?? string.Empty;
        _nameInput.Margin = new Padding(0, 0, 0, 14);

        _searchInput.ShowSearchIcon = true;
        _searchInput.ShowClearButton = true;
        _searchInput.PlaceholderText = "Find a contact";
        _searchInput.Size = new Size(452, 42);
        _searchInput.Margin = new Padding(0, 0, 0, 8);
        _searchInput.TextValueChanged += (_, _) => RenderContactChoices();
        _searchInput.ClearClicked += (_, _) => RenderContactChoices();

        _selectionCountLabel.Font = TallyTheme.SmallFont;
        _selectionCountLabel.ForeColor = TallyTheme.InkSecondary;
        _selectionCountLabel.AutoSize = true;
        _selectionCountLabel.UseMnemonic = false;
        _selectionCountLabel.Padding = new Padding(2, 0, 0, 8);

        _contactsList.CheckOnClick = true;
        _contactsList.IntegralHeight = false;
        _contactsList.BorderStyle = BorderStyle.None;
        _contactsList.BackColor = TallyTheme.Surface;
        _contactsList.ForeColor = TallyTheme.InkPrimary;
        _contactsList.Font = TallyTheme.BodyFont;
        _contactsList.Dock = DockStyle.Fill;
        _contactsList.ItemCheck += OnContactItemCheck;

        RoundedPanel listCard = new()
        {
            CornerRadius = 16,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Size = new Size(452, 304),
            Padding = new Padding(12),
            Margin = new Padding(0, 0, 0, 12)
        };
        listCard.Controls.Add(_contactsList);

        _errorBanner.CornerRadius = 10;
        _errorBanner.FillColor = TallyTheme.ErrorSurface;
        _errorBanner.BorderColor = TallyTheme.ErrorBorder;
        _errorBanner.BorderThickness = 1f;
        _errorBanner.AutoSize = true;
        _errorBanner.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _errorBanner.Width = 452;
        _errorBanner.Padding = new Padding(12, 8, 12, 8);
        _errorBanner.Margin = new Padding(0, 0, 0, 8);
        _errorBanner.Visible = false;

        _errorLabel.Font = TallyTheme.SmallBoldFont;
        _errorLabel.ForeColor = TallyTheme.ErrorInk;
        _errorLabel.AutoSize = true;
        _errorLabel.UseMnemonic = false;
        _errorLabel.MaximumSize = new Size(420, 0);
        _errorBanner.Controls.Add(_errorLabel);

        FlowLayoutPanel actions = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 8)
        };

        PillButton saveButton = new()
        {
            Text = IsEditMode ? "Save group" : "Create group",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 15,
            Size = new Size(290, 44),
            Margin = new Padding(0, 0, 10, 0)
        };
        saveButton.Click += SaveGroup;

        PillButton cancelButton = new()
        {
            Text = "Cancel",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 15,
            Size = new Size(152, 44),
            DialogResult = DialogResult.Cancel
        };

        actions.Controls.Add(saveButton);
        actions.Controls.Add(cancelButton);

        Label privacyCaption = new()
        {
            Text = "Your groups are saved on this device only",
            Font = TallyTheme.SmallFont,
            ForeColor = TallyTheme.InkSecondary,
            UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleCenter,
            Size = new Size(452, 22)
        };

        root.Controls.Add(eyebrow);
        root.Controls.Add(title);
        root.Controls.Add(nameCaption);
        root.Controls.Add(_nameInput);
        root.Controls.Add(_searchInput);
        root.Controls.Add(_selectionCountLabel);
        root.Controls.Add(listCard);
        root.Controls.Add(_errorBanner);
        root.Controls.Add(actions);
        root.Controls.Add(privacyCaption);

        AcceptButton = saveButton;
        CancelButton = cancelButton;
        Shown += (_, _) => _nameInput.FocusInput();
    }

    private void RenderContactChoices()
    {
        Guid? checkedContactId = _contactsList.SelectedItem is ContactChoice selectedChoice
            ? selectedChoice.Contact.Id
            : null;

        _contactsList.BeginUpdate();
        _contactsList.Items.Clear();

        string query = _searchInput.TextValue.Trim();
        IReadOnlyList<Contact> contacts = string.IsNullOrWhiteSpace(query)
            ? _contactManager.GetAllContacts()
            : _contactManager.SearchContacts(query);

        foreach (Contact contact in contacts)
        {
            int index = _contactsList.Items.Add(new ContactChoice(contact));
            _contactsList.SetItemChecked(index, _selectedContactIds.Contains(contact.Id));
            if (checkedContactId == contact.Id)
            {
                _contactsList.SelectedIndex = index;
            }
        }

        _contactsList.EndUpdate();
        UpdateSelectionCount();
    }

    private void OnContactItemCheck(object? sender, ItemCheckEventArgs e)
    {
        if (e.Index < 0 || e.Index >= _contactsList.Items.Count || _contactsList.Items[e.Index] is not ContactChoice choice)
        {
            return;
        }

        if (e.NewValue == CheckState.Checked)
        {
            _selectedContactIds.Add(choice.Contact.Id);
        }
        else
        {
            _selectedContactIds.Remove(choice.Contact.Id);
        }

        int count = _selectedContactIds.Count;
        _selectionCountLabel.Text = count == 1 ? "1 contact selected" : $"{count} contacts selected";
    }

    private void UpdateSelectionCount()
    {
        int count = _selectedContactIds.Count;
        _selectionCountLabel.Text = count == 1 ? "1 contact selected" : $"{count} contacts selected";
    }

    private void SaveGroup(object? sender, EventArgs e)
    {
        ContactGroup group = _existingGroup?.Clone() ?? new ContactGroup { Id = Guid.Empty };
        group.Name = _nameInput.TextValue.Trim();
        group.ContactIds = _selectedContactIds.ToList();

        if (!_groupManager.SaveGroup(group, out string errorMessage))
        {
            _errorLabel.Text = errorMessage;
            _errorBanner.Visible = true;
            _nameInput.SetErrorState(errorMessage.Contains("name", StringComparison.OrdinalIgnoreCase));
            return;
        }

        SavedGroup = group.Clone();
        DialogResult = DialogResult.OK;
        Close();
    }

    private sealed class ContactChoice
    {
        public Contact Contact { get; }

        public ContactChoice(Contact contact) => Contact = contact;

        public override string ToString() => $"{Contact.FullName}  ·  {Contact.PhoneNumber}";
    }
}
