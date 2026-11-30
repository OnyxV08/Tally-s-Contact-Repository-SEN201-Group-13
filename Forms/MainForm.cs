using System.Diagnostics;
using DigitalContactBook.BusinessLogic;
using DigitalContactBook.Controls;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Forms;

public enum AppView
{
    Welcome,
    Home,
    Records,
    Favorites,
    Groups,
    Settings
}

public enum RecordsDisplayMode
{
    GroupedList,
    Table
}

/// <summary>
/// Primary desktop shell for Tally's Digital Contact Book, coordinating sidebar navigation,
/// Home, Records (master-detail), Settings, and Welcome views.
/// </summary>
public partial class MainForm : Form
{
    private readonly ContactManager _manager;
    private readonly ContactGroupManager _groupManager;
    private AppView _currentView;
    private RecordsDisplayMode _recordsDisplayMode = RecordsDisplayMode.GroupedList;
    private Guid? _selectedContactId;
    private string _searchQuery = string.Empty;
    private bool _showFavoritesOnly;
    private Guid? _selectedGroupId;
    private bool _suppressSearchEvents;

    // Shell layout
    private readonly Panel _sidebarPanel = new();
    private readonly BufferedPanel _contentHost = new();
    private readonly PillButton _navHomeButton = new();
    private readonly PillButton _navRecordsButton = new();
    private readonly PillButton _navFavoritesButton = new();
    private readonly PillButton _navGroupsButton = new();
    private readonly PillButton _navSettingsButton = new();
    private readonly Label _sidebarCountLabel = new();

    // Floating toast notification
    private readonly RoundedPanel _toastBanner = new();
    private readonly Label _toastLabel = new();
    private readonly System.Windows.Forms.Timer _toastTimer = new();

    // View panels
    private readonly BufferedPanel _welcomeViewPanel = new();
    private readonly BufferedPanel _homeViewPanel = new();
    private readonly BufferedPanel _recordsViewPanel = new();
    private readonly BufferedPanel _groupsViewPanel = new();
    private readonly BufferedPanel _settingsViewPanel = new();

    // Welcome dynamic controls
    private readonly Label _welcomeCountPill = new();
    private readonly FlowLayoutPanel _welcomePreviewRowsPanel = new();

    // Home dynamic controls
    private readonly Label _homeEyebrowLabel = new();
    private readonly Label _homeTitleLabel = new();
    private readonly RoundedPanel _homeHeroCard = new();
    private readonly FlowLayoutPanel _homeRecentListPanel = new();
    private readonly RoundedTextBox _homeQuickSearchInput = new();

    // Records dynamic controls
    private readonly Label _recordsEyebrowLabel = new();
    private readonly Label _recordsTitleLabel = new();
    private readonly RoundedTextBox _recordsSearchInput = new();
    private readonly PillButton _clearSearchButton = new();
    private readonly Label _recordsCountPill = new();
    private readonly Label _recordsSortCaption = new();
    private readonly PillButton _listModeButton = new();
    private readonly PillButton _tableModeButton = new();
    private readonly Panel _masterContentPanel = new();
    private readonly Panel _detailContentPanel = new();
    private DataGridView? _contactsGrid;

    // Groups dynamic controls
    private readonly Label _groupsCountLabel = new();
    private readonly FlowLayoutPanel _groupsListPanel = new();
    private readonly Panel _groupDetailPanel = new();

    // Settings dynamic controls
    private readonly Label _settingsStoragePathLabel = new();
    private readonly Label _settingsStorageStatusLabel = new();

    public MainForm(ContactManager manager)
    {
        _manager = manager ?? throw new ArgumentNullException(nameof(manager));
        _groupManager = new ContactGroupManager(_manager);

        InitializeShell();
        DoubleBuffered = true;
        BuildWelcomeView();
        BuildHomeView();
        BuildRecordsView();
        BuildGroupsView();
        BuildSettingsView();

        _toastTimer.Interval = 3600;
        _toastTimer.Tick += (_, _) =>
        {
            _toastTimer.Stop();
            _toastBanner.Visible = false;
        };

        // Start on Welcome if this is a fresh repository with no saved JSON file yet;
        // otherwise load directly into Records as specified in Section 5.2.
        AppView initialView = _manager.HasExistingStorageFile ? AppView.Records : AppView.Welcome;
        RefreshNavigationCounts();
        SwitchView(initialView);
    }

    private void InitializeShell()
    {
        Text = "Tally — Digital Contact Book";
        Icon = TallyAssets.AppIcon;
        MinimumSize = new Size(1060, 700);
        Size = new Size(1280, 820);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = TallyTheme.Canvas;
        Font = TallyTheme.BodyFont;

        // Sidebar Navigation Rail
        _sidebarPanel.Dock = DockStyle.Left;
        _sidebarPanel.Width = 264;
        _sidebarPanel.BackColor = TallyTheme.SidebarSurface;
        _sidebarPanel.Padding = new Padding(18, 22, 18, 20);

        // Brand Header using Tally logo.png
        FlowLayoutPanel brandHeader = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(2, 0, 2, 14),
            Cursor = Cursors.Hand
        };

        RoundedPanel sidebarLogoBadge = TallyAssets.CreateLogoBadge(52, cornerRadius: 14, innerPadding: 7);
        sidebarLogoBadge.Cursor = Cursors.Hand;
        sidebarLogoBadge.Margin = new Padding(0, 0, 0, 10);

        Label brandEyebrow = TallyAssets.CreateWrappedLabel(
            "CONTACTS, WITHOUT THE CLUTTER",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            maxWidth: 224,
            padding: new Padding(0, 0, 0, 2));
        brandEyebrow.Cursor = Cursors.Hand;

        Label brandSubtitle = TallyAssets.CreateWrappedLabel(
            "Contact Repository",
            TallyTheme.SmallBoldFont,
            TallyTheme.InkPrimary,
            maxWidth: 224,
            padding: new Padding(0, 0, 0, 4));
        brandSubtitle.Cursor = Cursors.Hand;

        EventHandler openWelcome = (_, _) => SwitchView(AppView.Welcome);
        AttachClickRecursive(brandHeader, openWelcome);

        brandHeader.Controls.Add(sidebarLogoBadge);
        brandHeader.Controls.Add(brandEyebrow);
        brandHeader.Controls.Add(brandSubtitle);

        // Nav Buttons
        FlowLayoutPanel navContainer = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 8, 0, 0)
        };

        ConfigureNavButton(_navHomeButton, "⌂   Home", () => SwitchView(AppView.Home));
        ConfigureNavButton(_navRecordsButton, "☰   Records", () => SwitchView(AppView.Records));
        ConfigureNavButton(_navFavoritesButton, "☆   Favorites", () => SwitchView(AppView.Favorites));
        ConfigureNavButton(_navGroupsButton, "▦   Groups", () => SwitchView(AppView.Groups));
        ConfigureNavButton(_navSettingsButton, "⚙   Settings", () => SwitchView(AppView.Settings));

        navContainer.Controls.Add(_navHomeButton);
        navContainer.Controls.Add(_navRecordsButton);
        navContainer.Controls.Add(_navFavoritesButton);
        navContainer.Controls.Add(_navGroupsButton);
        navContainer.Controls.Add(_navSettingsButton);

        // Bottom Local Vault Card in Sidebar
        RoundedPanel sidebarFooterCard = new()
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 16,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(14, 12, 14, 12)
        };

        FlowLayoutPanel vaultStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label vaultEyebrow = TallyAssets.CreateWrappedLabel(
            "LOCAL STORAGE",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            maxWidth: 196,
            padding: new Padding(0, 0, 0, 4));

        _sidebarCountLabel.Font = TallyTheme.BodyBoldFont;
        _sidebarCountLabel.ForeColor = TallyTheme.InkPrimary;
        _sidebarCountLabel.AutoSize = true;
        _sidebarCountLabel.UseMnemonic = false;
        _sidebarCountLabel.MaximumSize = new Size(196, 0);
        _sidebarCountLabel.Padding = new Padding(0, 0, 0, 4);

        Label vaultPromise = TallyAssets.CreateWrappedLabel(
            "✓ Saved on this device only",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: 196,
            padding: new Padding(0));

        vaultStack.Controls.Add(vaultEyebrow);
        vaultStack.Controls.Add(_sidebarCountLabel);
        vaultStack.Controls.Add(vaultPromise);
        sidebarFooterCard.Controls.Add(vaultStack);

        _sidebarPanel.Controls.Add(sidebarFooterCard);
        _sidebarPanel.Controls.Add(navContainer);
        _sidebarPanel.Controls.Add(brandHeader);

        // Main Content Host
        _contentHost.Dock = DockStyle.Fill;
        _contentHost.BackColor = TallyTheme.Canvas;

        // Toast Banner (docked top-floating overlay inside _contentHost)
        _toastBanner.CornerRadius = 14;
        _toastBanner.FillColor = TallyTheme.ToastBackground;
        _toastBanner.BorderThickness = 0f;
        _toastBanner.Size = new Size(340, 44);
        _toastBanner.Visible = false;
        _toastBanner.Padding = new Padding(16, 8, 16, 8);
        _toastBanner.Anchor = AnchorStyles.Top | AnchorStyles.Right;

        _toastLabel.Font = TallyTheme.SmallBoldFont;
        _toastLabel.ForeColor = TallyTheme.ToastForeground;
        _toastLabel.Dock = DockStyle.Fill;
        _toastLabel.UseMnemonic = false;
        _toastLabel.TextAlign = ContentAlignment.MiddleLeft;
        _toastBanner.Controls.Add(_toastLabel);

        _contentHost.Resize += (_, _) => PositionToastBanner();

        Controls.Add(_contentHost);
        Controls.Add(_sidebarPanel);

        _contentHost.Controls.Add(_welcomeViewPanel);
        _contentHost.Controls.Add(_homeViewPanel);
        _contentHost.Controls.Add(_recordsViewPanel);
        _contentHost.Controls.Add(_groupsViewPanel);
        _contentHost.Controls.Add(_settingsViewPanel);
        _contentHost.Controls.Add(_toastBanner);
        _toastBanner.BringToFront();
    }

    private static void AttachClickRecursive(Control root, EventHandler handler)
    {
        root.Click += handler;
        foreach (Control child in root.Controls)
        {
            AttachClickRecursive(child, handler);
        }
    }

    private static void ConfigureNavButton(PillButton button, string text, Action onClick)
    {
        button.Text = text;
        button.Variant = PillButtonVariant.NavInactive;
        button.CornerRadius = 14;
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.HorizontalPadding = 16;
        button.Size = new Size(226, 44);
        button.Margin = new Padding(0, 0, 0, 8);
        button.Click += (_, _) => onClick();
    }

    private void PositionToastBanner()
    {
        _toastBanner.Location = new Point(
            Math.Max(20, _contentHost.ClientSize.Width - _toastBanner.Width - 32),
            20);
    }

    private void ShowToast(string message)
    {
        string fullMessage = $"✓  {message}";
        _toastLabel.Text = fullMessage;
        Size textSize = TextRenderer.MeasureText(fullMessage, TallyTheme.SmallBoldFont);
        _toastBanner.Width = Math.Clamp(textSize.Width + 44, 240, 520);
        _toastBanner.Height = Math.Max(42, textSize.Height + 18);
        PositionToastBanner();
        _toastBanner.Visible = true;
        _toastBanner.BringToFront();
        _toastTimer.Stop();
        _toastTimer.Start();
    }

    private void SwitchView(AppView view)
    {
        if (view == AppView.Records)
        {
            _showFavoritesOnly = false;
        }
        else if (view == AppView.Favorites)
        {
            _showFavoritesOnly = true;
        }

        _currentView = view;

        _contentHost.SuspendLayout();
        _sidebarPanel.SuspendLayout();
        _sidebarPanel.Visible = view != AppView.Welcome;

        _welcomeViewPanel.Visible = view == AppView.Welcome;
        _homeViewPanel.Visible = view == AppView.Home;
        _recordsViewPanel.Visible = view == AppView.Records || view == AppView.Favorites;
        _groupsViewPanel.Visible = view == AppView.Groups;
        _settingsViewPanel.Visible = view == AppView.Settings;

        Control activeView = view switch
        {
            AppView.Welcome => _welcomeViewPanel,
            AppView.Home => _homeViewPanel,
            AppView.Records or AppView.Favorites => _recordsViewPanel,
            AppView.Groups => _groupsViewPanel,
            _ => _settingsViewPanel
        };
        activeView.BringToFront();
        _toastBanner.BringToFront();

        _navHomeButton.Variant = view == AppView.Home ? PillButtonVariant.NavActive : PillButtonVariant.NavInactive;
        _navRecordsButton.Variant = view == AppView.Records ? PillButtonVariant.NavActive : PillButtonVariant.NavInactive;
        _navFavoritesButton.Variant = view == AppView.Favorites ? PillButtonVariant.NavActive : PillButtonVariant.NavInactive;
        _navGroupsButton.Variant = view == AppView.Groups ? PillButtonVariant.NavActive : PillButtonVariant.NavInactive;
        _navSettingsButton.Variant = view == AppView.Settings ? PillButtonVariant.NavActive : PillButtonVariant.NavInactive;

        if (view == AppView.Records || view == AppView.Favorites)
        {
            RenderRecordsMasterList();
            RenderRecordDetailPane();
        }
        else if (view == AppView.Home)
        {
            RefreshHomeView();
        }
        else if (view == AppView.Welcome)
        {
            RefreshWelcomeView();
        }
        else if (view == AppView.Settings)
        {
            RefreshSettingsView();
        }
        else if (view == AppView.Groups)
        {
            RefreshGroupsView();
        }

        _sidebarPanel.ResumeLayout(true);
        _contentHost.ResumeLayout(true);
    }

    private void RefreshAllData()
    {
        RefreshNavigationCounts();

        if (_currentView == AppView.Home)
        {
            RefreshHomeView();
        }
        else if (_currentView == AppView.Records || _currentView == AppView.Favorites)
        {
            RenderRecordsMasterList();
            RenderRecordDetailPane();
        }
        else if (_currentView == AppView.Welcome)
        {
            RefreshWelcomeView();
        }
        else if (_currentView == AppView.Settings)
        {
            RefreshSettingsView();
        }
        else if (_currentView == AppView.Groups)
        {
            RefreshGroupsView();
        }
    }

    private void RefreshNavigationCounts()
    {
        int total = _manager.Count;
        _sidebarCountLabel.Text = total == 1 ? "1 record" : $"{total} records";
        _navRecordsButton.Text = total > 0 ? $"☰   Records ({total})" : "☰   Records";
        int favorites = _manager.GetFavoriteContacts().Count;
        _navFavoritesButton.Text = favorites > 0 ? $"☆   Favorites ({favorites})" : "☆   Favorites";
        int groups = _groupManager.GetAllGroups().Count;
        _navGroupsButton.Text = groups > 0 ? $"▦   Groups ({groups})" : "▦   Groups";
    }

    private void OpenAddContactDialog()
    {
        using ContactEditorForm editor = new(_manager);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.SavedContact is not null)
        {
            _selectedContactId = editor.SavedContact.Id;
            _searchQuery = string.Empty;
            SyncSearchInputs(string.Empty);

            RefreshAllData();
            SwitchView(AppView.Records);
            ShowToast("Record saved on this device");
        }
    }

    private void OpenEditContactDialog(Contact contact)
    {
        using ContactEditorForm editor = new(_manager, contact);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.SavedContact is not null)
        {
            _selectedContactId = editor.SavedContact.Id;
            RefreshAllData();
            ShowToast("Changes saved on this device");
        }
    }

    private void OpenDeleteConfirmationDialog(Contact contact)
    {
        using DeleteConfirmationForm confirm = new(contact);
        if (confirm.ShowDialog(this) == DialogResult.Yes)
        {
            string deletedName = contact.FullName;
            if (_manager.DeleteContact(contact.Id))
            {
                if (_selectedContactId == contact.Id)
                {
                    _selectedContactId = null;
                }

                _groupManager.RemoveContactFromAllGroups(contact.Id);

                RefreshAllData();
                ShowToast($"{deletedName} was deleted");
            }
        }
    }

    private void ToggleFavorite(Contact contact)
    {
        bool isFavorite = _manager.ToggleFavorite(contact.Id);
        RefreshNavigationCounts();

        Contact? updated = _manager.GetContactById(contact.Id);
        if (updated is not null)
        {
            if (_currentView == AppView.Welcome)
            {
                UpdateFavoriteIndicators(_welcomeViewPanel, updated);
            }
            else if (_currentView == AppView.Home)
            {
                UpdateFavoriteIndicators(_homeViewPanel, updated);
            }
            else if (_currentView == AppView.Records)
            {
                UpdateFavoriteIndicators(_recordsViewPanel, updated);
                UpdateFavoriteTableCell(updated);
            }
            else if (_currentView == AppView.Groups)
            {
                UpdateFavoriteIndicators(_groupsViewPanel, updated);
            }
        }

        if (_currentView == AppView.Favorites)
        {
            RenderRecordsMasterList();
            RenderRecordDetailPane();
        }

        ShowToast(isFavorite ? $"{contact.FullName} added to favorites" : $"{contact.FullName} removed from favorites");
    }

    private void UpdateFavoriteTableCell(Contact updated)
    {
        if (_contactsGrid is null)
        {
            return;
        }

        foreach (DataGridViewRow gridRow in _contactsGrid.Rows)
        {
            if (gridRow.Tag is Guid id && id == updated.Id)
            {
                DataGridViewCell favoriteCell = gridRow.Cells["Favorite"];
                favoriteCell.Value = updated.IsFavorite ? "★" : "☆";
                favoriteCell.Style.ForeColor = updated.IsFavorite
                    ? TallyTheme.LavenderHover
                    : TallyTheme.InkTertiary;
                break;
            }
        }
    }

    private static void UpdateFavoriteIndicators(Control container, Contact updated)
    {
        foreach (Control child in container.Controls)
        {
            if (child is ContactRowControl row && row.Contact.Id == updated.Id)
            {
                row.Contact = updated.Clone();
            }

            if (child.HasChildren)
            {
                UpdateFavoriteIndicators(child, updated);
            }
        }
    }

    private void SyncSearchInputs(string value)
    {
        _suppressSearchEvents = true;
        _recordsSearchInput.TextValue = value;
        _homeQuickSearchInput.TextValue = value;
        _suppressSearchEvents = false;
    }

    private void CopyToClipboardWithToast(string value, string toastPrefix)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        try
        {
            Clipboard.SetText(value);
            ShowToast($"{toastPrefix}: {value}");
        }
        catch
        {
            ShowToast("Unable to access clipboard");
        }
    }

    private void OpenStorageFolderInExplorer()
    {
        try
        {
            string? dir = Path.GetDirectoryName(_manager.StorageFilePath);
            if (!string.IsNullOrWhiteSpace(dir))
            {
                Directory.CreateDirectory(dir);
                if (File.Exists(_manager.StorageFilePath))
                {
                    Process.Start("explorer.exe", $"/select,\"{_manager.StorageFilePath}\"");
                }
                else
                {
                    Process.Start("explorer.exe", $"\"{dir}\"");
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Could not open folder: {ex.Message}", "Tally", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    // -----------------------------------------------------------------------
    // Export Contacts
    // -----------------------------------------------------------------------

    private void ExportContacts()
    {
        // Use the currently filtered set if a search is active, otherwise export all.
        IReadOnlyList<Contact> contacts = string.IsNullOrWhiteSpace(_searchQuery)
            ? _manager.GetAllContacts()
            : _manager.SearchContacts(_searchQuery);

        if (contacts.Count == 0)
        {
            ShowToast("No contacts to export.");
            return;
        }

        using SaveFileDialog dialog = new()
        {
            Title = "Export contacts — Tally",
            Filter = "CSV file (*.csv)|*.csv|Text file (*.txt)|*.txt",
            FilterIndex = 1,
            DefaultExt = "csv",
            FileName = "tally-contacts"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        bool isCsv = Path.GetExtension(dialog.FileName)
                         .Equals(".csv", StringComparison.OrdinalIgnoreCase);
        try
        {
            if (isCsv)
                ContactExporter.ExportToCsv(contacts, dialog.FileName);
            else
                ContactExporter.ExportToTxt(contacts, dialog.FileName);

            ShowToast($"Exported {contacts.Count} contact{(contacts.Count == 1 ? "" : "s")}.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                $"Export failed: {ex.Message}",
                "Tally",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}
