using DigitalContactBook.Controls;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Forms;

public partial class MainForm
{
    private void BuildGroupsView()
    {
        _groupsViewPanel.Dock = DockStyle.Fill;
        _groupsViewPanel.BackColor = TallyTheme.Canvas;
        _groupsViewPanel.Padding = new Padding(34, 28, 34, 28);

        TableLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = Padding.Empty
        };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        TableLayoutPanel header = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 18)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        FlowLayoutPanel titleStack = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };

        Label eyebrow = TallyAssets.CreateWrappedLabel(
            "YOUR COLLECTIONS",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 0, 0, 4));
        Label title = TallyAssets.CreateWrappedLabel(
            "Groups",
            TallyTheme.HeroTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0));

        titleStack.Controls.Add(eyebrow);
        titleStack.Controls.Add(title);

        PillButton createButton = new()
        {
            Text = "+  New Group",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(144, 44),
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            Margin = new Padding(8, 0, 0, 2)
        };
        createButton.Click += (_, _) => CreateContactGroup();

        header.Controls.Add(titleStack, 0, 0);
        header.Controls.Add(createButton, 1, 0);

        TableLayoutPanel content = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0)
        };
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38f));
        content.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62f));
        content.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        RoundedPanel groupsCard = new()
        {
            Dock = DockStyle.Fill,
            CornerRadius = 20,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 14, 0)
        };

        TableLayoutPanel groupsCardLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        groupsCardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        groupsCardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        groupsCardLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        TableLayoutPanel groupsCardHeader = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(4, 2, 4, 12)
        };
        groupsCardHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        groupsCardHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Label groupsCaption = TallyAssets.CreateWrappedLabel(
            "YOUR GROUPS",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 4, 0, 0));
        groupsCaption.Anchor = AnchorStyles.Left;

        _groupsCountLabel.Font = TallyTheme.SmallBoldFont;
        _groupsCountLabel.ForeColor = TallyTheme.InkPrimary;
        _groupsCountLabel.BackColor = TallyTheme.LavenderSoft;
        _groupsCountLabel.AutoSize = true;
        _groupsCountLabel.UseMnemonic = false;
        _groupsCountLabel.Padding = new Padding(10, 4, 10, 4);
        _groupsCountLabel.Anchor = AnchorStyles.Right;

        groupsCardHeader.Controls.Add(groupsCaption, 0, 0);
        groupsCardHeader.Controls.Add(_groupsCountLabel, 1, 0);

        _groupsListPanel.Dock = DockStyle.Fill;
        _groupsListPanel.FlowDirection = FlowDirection.TopDown;
        _groupsListPanel.WrapContents = false;
        _groupsListPanel.AutoScroll = true;
        _groupsListPanel.BackColor = Color.Transparent;
        _groupsListPanel.Resize += (_, _) =>
        {
            int width = Math.Max(180, _groupsListPanel.ClientSize.Width - 8);
            foreach (Control control in _groupsListPanel.Controls)
            {
                control.Width = width;
            }
        };

        groupsCardLayout.Controls.Add(groupsCardHeader, 0, 0);
        groupsCardLayout.Controls.Add(_groupsListPanel, 0, 1);
        groupsCard.Controls.Add(groupsCardLayout);

        RoundedPanel detailCard = new()
        {
            Dock = DockStyle.Fill,
            CornerRadius = 20,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(18),
            Margin = new Padding(0)
        };
        _groupDetailPanel.Dock = DockStyle.Fill;
        _groupDetailPanel.BackColor = Color.Transparent;
        _groupDetailPanel.AutoScroll = true;
        detailCard.Controls.Add(_groupDetailPanel);

        content.Controls.Add(groupsCard, 0, 0);
        content.Controls.Add(detailCard, 1, 0);
        root.Controls.Add(header, 0, 0);
        root.Controls.Add(content, 0, 1);
        _groupsViewPanel.Controls.Add(root);
    }

    private void RefreshGroupsView()
    {
        IReadOnlyList<ContactGroup> groups = _groupManager.GetAllGroups();
        _groupsCountLabel.Text = groups.Count == 1 ? "1 group" : $"{groups.Count} groups";

        if (_selectedGroupId.HasValue && groups.All(group => group.Id != _selectedGroupId.Value))
        {
            _selectedGroupId = null;
        }
        if (!_selectedGroupId.HasValue && groups.Count > 0)
        {
            _selectedGroupId = groups[0].Id;
        }

        ClearAndDisposeControls(_groupsListPanel);
        if (groups.Count == 0)
        {
            Label empty = TallyAssets.CreateWrappedLabel(
                "Your groups will appear here.",
                TallyTheme.SmallFont,
                TallyTheme.InkSecondary,
                maxWidth: Math.Max(180, _groupsListPanel.ClientSize.Width - 16),
                padding: new Padding(8, 8, 8, 0));
            _groupsListPanel.Controls.Add(empty);
        }
        else
        {
            int width = Math.Max(180, _groupsListPanel.ClientSize.Width - 8);
            foreach (ContactGroup group in groups)
            {
                int memberCount = _groupManager.GetGroupContacts(group.Id).Count;
                PillButton groupButton = new()
                {
                    Text = $"▦  {group.Name}  ·  {memberCount}",
                    Variant = _selectedGroupId == group.Id
                        ? PillButtonVariant.PrimaryDark
                        : PillButtonVariant.OutlineWhite,
                    CornerRadius = 12,
                    TextAlign = ContentAlignment.MiddleLeft,
                    HorizontalPadding = 12,
                    Size = new Size(width, 44),
                    Margin = new Padding(0, 0, 0, 8),
                    Tag = group.Id
                };
                groupButton.Click += (_, _) =>
                {
                    _selectedGroupId = group.Id;
                    RefreshGroupsView();
                };
                _groupsListPanel.Controls.Add(groupButton);
            }
        }

        RenderSelectedGroup();
    }

    private void RenderSelectedGroup()
    {
        _groupDetailPanel.SuspendLayout();
        ClearAndDisposeControls(_groupDetailPanel);

        ContactGroup? group = _selectedGroupId.HasValue
            ? _groupManager.GetGroupById(_selectedGroupId.Value)
            : null;

        if (group is null)
        {
            FlowLayoutPanel emptyStack = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(8, 8, 8, 0)
            };
            Label emptyTitle = TallyAssets.CreateWrappedLabel(
                "Give your people a place.",
                TallyTheme.PageTitleFont,
                TallyTheme.InkPrimary,
                padding: new Padding(0, 0, 0, 8));
            Label emptyBody = TallyAssets.CreateWrappedLabel(
                "Create a group, choose a name, and add any contacts you want to keep together.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: Math.Max(240, _groupDetailPanel.ClientSize.Width - 64),
                padding: new Padding(0, 0, 0, 18));
            PillButton createButton = new()
            {
                Text = "+  Create your first group",
                Variant = PillButtonVariant.PrimaryDark,
                CornerRadius = 14,
                AutoSize = true,
                MinimumSize = new Size(210, 44)
            };
            createButton.Click += (_, _) => CreateContactGroup();
            emptyStack.Controls.Add(emptyTitle);
            emptyStack.Controls.Add(emptyBody);
            emptyStack.Controls.Add(createButton);
            _groupDetailPanel.Controls.Add(emptyStack);
            _groupDetailPanel.ResumeLayout();
            return;
        }

        IReadOnlyList<Contact> members = _groupManager.GetGroupContacts(group.Id);
        int innerWidth = Math.Max(240, _groupDetailPanel.ClientSize.Width - 44);

        TableLayoutPanel header = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 2, 0, 14)
        };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        header.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label groupTitle = TallyAssets.CreateWrappedLabel(
            group.Name,
            TallyTheme.PageTitleFont,
            TallyTheme.InkPrimary,
            maxWidth: Math.Max(140, innerWidth - 180),
            padding: new Padding(0, 0, 6, 2));
        groupTitle.Anchor = AnchorStyles.Left;

        FlowLayoutPanel actions = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0)
        };

        PillButton editButton = new()
        {
            Text = "Edit group",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 11,
            AutoSize = true,
            MinimumSize = new Size(94, 34),
            Margin = new Padding(0, 0, 6, 0)
        };
        editButton.Click += (_, _) => EditContactGroup(group);

        PillButton deleteButton = new()
        {
            Text = "Delete",
            Variant = PillButtonVariant.DangerGhost,
            CornerRadius = 11,
            AutoSize = true,
            MinimumSize = new Size(68, 34),
            Margin = new Padding(0)
        };
        deleteButton.Click += (_, _) => DeleteContactGroup(group);

        actions.Controls.Add(editButton);
        actions.Controls.Add(deleteButton);

        Label countLabel = TallyAssets.CreateWrappedLabel(
            members.Count == 1 ? "1 person in this group" : $"{members.Count} people in this group",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: innerWidth,
            padding: new Padding(0, 0, 0, 0));

        header.Controls.Add(groupTitle, 0, 0);
        header.Controls.Add(actions, 1, 0);
        header.Controls.Add(countLabel, 0, 1);
        header.SetColumnSpan(countLabel, 2);

        if (members.Count == 0)
        {
            Label noMembers = TallyAssets.CreateWrappedLabel(
                "This group is empty. Choose Edit group to add contacts.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: innerWidth,
                padding: new Padding(0, 12, 0, 0));
            noMembers.Dock = DockStyle.Top;
            _groupDetailPanel.Controls.Add(noMembers);
        }
        else
        {
            FlowLayoutPanel memberList = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 8, 0, 0)
            };

            for (int i = 0; i < members.Count; i++)
            {
                Contact contact = members[i];
                ContactRowControl row = new(contact, showEmailHint: true, showDivider: i < members.Count - 1)
                {
                    Width = innerWidth,
                    IsSelected = _selectedContactId == contact.Id
                };
                row.ContactSelected += (_, selected) =>
                {
                    _selectedContactId = selected.Id;
                    SwitchView(AppView.Records);
                };
                row.ContactDoubleClicked += (_, selected) => OpenEditContactDialog(selected);
                row.FavoriteToggled += (_, selected) => ToggleFavorite(selected);
                memberList.Controls.Add(row);
            }

            memberList.Resize += (_, _) =>
            {
                int width = Math.Max(220, _groupDetailPanel.ClientSize.Width - 44);
                foreach (Control control in memberList.Controls)
                {
                    control.Width = width;
                }
            };
            _groupDetailPanel.Controls.Add(memberList);
        }

        _groupDetailPanel.Controls.Add(header);
        _groupDetailPanel.ResumeLayout();
    }

    private void CreateContactGroup()
    {
        using ContactGroupEditorForm editor = new(_manager, _groupManager);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.SavedGroup is not null)
        {
            _selectedGroupId = editor.SavedGroup.Id;
            RefreshNavigationCounts();
            RefreshGroupsView();
            ShowToast($"{editor.SavedGroup.Name} group created");
        }
    }

    private void EditContactGroup(ContactGroup group)
    {
        using ContactGroupEditorForm editor = new(_manager, _groupManager, group);
        if (editor.ShowDialog(this) == DialogResult.OK && editor.SavedGroup is not null)
        {
            _selectedGroupId = editor.SavedGroup.Id;
            RefreshNavigationCounts();
            RefreshGroupsView();
            ShowToast($"{editor.SavedGroup.Name} group updated");
        }
    }

    private void DeleteContactGroup(ContactGroup group)
    {
        DialogResult answer = MessageBox.Show(
            this,
            $"Delete the '{group.Name}' group? The contacts in it will not be deleted.",
            "Delete Group — Tally",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (answer == DialogResult.Yes && _groupManager.DeleteGroup(group.Id))
        {
            _selectedGroupId = null;
            RefreshNavigationCounts();
            RefreshGroupsView();
            ShowToast($"{group.Name} group deleted");
        }
    }
}
