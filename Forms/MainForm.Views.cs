using DigitalContactBook.Controls;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Forms;

public partial class MainForm
{
    private static readonly Font BookGlyphFont = new("Segoe UI Emoji", 14f);
    private static readonly Font FavoriteTableFont = new("Segoe UI Symbol", 12f, FontStyle.Regular);

    private void BuildWelcomeView()
    {
        _welcomeViewPanel.Dock = DockStyle.Fill;
        _welcomeViewPanel.BackColor = TallyTheme.Canvas;
        _welcomeViewPanel.Padding = new Padding(36);
        _welcomeViewPanel.AutoScroll = true;

        RoundedPanel containerCard = new()
        {
            CornerRadius = 26,
            FillColor = TallyTheme.Lavender,
            BorderThickness = 0f,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(920, 520),
            MaximumSize = new Size(1040, 0),
            Padding = new Padding(44)
        };

        TableLayoutPanel splitGrid = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        splitGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        splitGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
        splitGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Left side: Editorial Hero with Tally logo.png
        FlowLayoutPanel leftHero = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 6, 28, 6)
        };

        Label eyebrow = TallyAssets.CreateWrappedLabel(
            "CONTACTS, WITHOUT THE CLUTTER",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            maxWidth: 400,
            padding: new Padding(0, 0, 0, 12));

        RoundedPanel welcomeLogoBadge = TallyAssets.CreateLogoBadge(74, cornerRadius: 18, innerPadding: 10);
        welcomeLogoBadge.Margin = new Padding(0, 0, 0, 18);

        Label headline = TallyAssets.CreateWrappedLabel(
            "Your people.\nIn one place.",
            TallyTheme.HeroTitleFont,
            TallyTheme.InkPrimary,
            maxWidth: 400,
            padding: new Padding(0, 0, 0, 10));

        Label subtitle = TallyAssets.CreateWrappedLabel(
            "Tally's contact repository — fast search, clean records, and local-first privacy.",
            TallyTheme.BodyFont,
            TallyTheme.InkSecondary,
            maxWidth: 390,
            padding: new Padding(0, 0, 0, 26));

        PillButton openRepoButton = new()
        {
            Text = "→  Open my repository",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 18,
            AutoSize = true,
            MinimumSize = new Size(260, 48),
            Margin = new Padding(0, 0, 0, 12)
        };
        openRepoButton.Click += (_, _) => SwitchView(_manager.Count > 0 ? AppView.Records : AppView.Home);

        Label privacyFootnote = TallyAssets.CreateWrappedLabel(
            "No account. No cloud. Just your contacts.",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: 390,
            padding: new Padding(0));

        leftHero.Controls.Add(eyebrow);
        leftHero.Controls.Add(welcomeLogoBadge);
        leftHero.Controls.Add(headline);
        leftHero.Controls.Add(subtitle);
        leftHero.Controls.Add(openRepoButton);
        leftHero.Controls.Add(privacyFootnote);

        // Right side: White "Your Little Black Book" Preview Card
        RoundedPanel previewCard = new()
        {
            CornerRadius = 22,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(400, 420),
            Padding = new Padding(24)
        };

        TableLayoutPanel previewLayout = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.Transparent
        };
        previewLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        previewLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        previewLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        TableLayoutPanel previewHeader = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 14)
        };
        previewHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        previewHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        previewHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label previewEyebrow = TallyAssets.CreateWrappedLabel(
            "YOUR LITTLE BLACK BOOK",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 6, 8, 4));
        previewEyebrow.Anchor = AnchorStyles.Left;

        _welcomeCountPill.Font = TallyTheme.SmallBoldFont;
        _welcomeCountPill.BackColor = TallyTheme.InkPrimary;
        _welcomeCountPill.ForeColor = Color.White;
        _welcomeCountPill.AutoSize = true;
        _welcomeCountPill.UseMnemonic = false;
        _welcomeCountPill.Padding = new Padding(12, 5, 12, 5);
        _welcomeCountPill.Anchor = AnchorStyles.Right;

        previewHeader.Controls.Add(previewEyebrow, 0, 0);
        previewHeader.Controls.Add(_welcomeCountPill, 1, 0);

        _welcomePreviewRowsPanel.Dock = DockStyle.Fill;
        _welcomePreviewRowsPanel.AutoSize = true;
        _welcomePreviewRowsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _welcomePreviewRowsPanel.FlowDirection = FlowDirection.TopDown;
        _welcomePreviewRowsPanel.WrapContents = false;
        _welcomePreviewRowsPanel.BackColor = Color.Transparent;

        Label previewFooter = TallyAssets.CreateWrappedLabel(
            "✓  Always close. Always organised.",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: 360,
            padding: new Padding(0, 14, 0, 0));

        previewLayout.Controls.Add(previewHeader, 0, 0);
        previewLayout.Controls.Add(_welcomePreviewRowsPanel, 0, 1);
        previewLayout.Controls.Add(previewFooter, 0, 2);
        previewCard.Controls.Add(previewLayout);

        splitGrid.Controls.Add(leftHero, 0, 0);
        splitGrid.Controls.Add(previewCard, 1, 0);
        containerCard.Controls.Add(splitGrid);

        void CenterWelcomeCard()
        {
            containerCard.Location = new Point(
                Math.Max(24, (_welcomeViewPanel.ClientSize.Width - containerCard.Width) / 2),
                Math.Max(24, (_welcomeViewPanel.ClientSize.Height - containerCard.Height) / 2));
        }

        _welcomeViewPanel.Controls.Add(containerCard);
        _welcomeViewPanel.Resize += (_, _) => CenterWelcomeCard();
        containerCard.SizeChanged += (_, _) => CenterWelcomeCard();
    }

    private void RefreshWelcomeView()
    {
        int count = _manager.Count;
        _welcomeCountPill.Text = count == 1 ? "1 record" : $"{count} records";

        ClearAndDisposeControls(_welcomePreviewRowsPanel);

        IReadOnlyList<Contact> previewContacts = _manager.GetAllContacts().Take(4).ToList();
        if (previewContacts.Count == 0)
        {
            RoundedPanel emptyPreview = new()
            {
                CornerRadius = 16,
                FillColor = TallyTheme.LavenderSoft,
                BorderThickness = 0f,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Width = 370,
                Padding = new Padding(20)
            };

            FlowLayoutPanel emptyStack = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            Label emptyTitle = TallyAssets.CreateWrappedLabel(
                "Ready for your first connection.",
                TallyTheme.SectionTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: 330,
                padding: new Padding(0, 0, 0, 8));

            Label emptyCopy = TallyAssets.CreateWrappedLabel(
                "Add contacts with names, phone numbers, emails, addresses, and notes — stored locally in JSON on your Windows profile.",
                TallyTheme.SmallFont,
                TallyTheme.InkSecondary,
                maxWidth: 330,
                padding: new Padding(0));

            emptyStack.Controls.Add(emptyTitle);
            emptyStack.Controls.Add(emptyCopy);
            emptyPreview.Controls.Add(emptyStack);
            _welcomePreviewRowsPanel.Controls.Add(emptyPreview);
            return;
        }

        for (int i = 0; i < previewContacts.Count; i++)
        {
            Contact contact = previewContacts[i];
            ContactRowControl row = new(contact, showEmailHint: false, showDivider: i < previewContacts.Count - 1)
            {
                Width = 370
            };
            row.ContactSelected += (_, c) =>
            {
                _selectedContactId = c.Id;
                SwitchView(AppView.Records);
            };
            row.FavoriteToggled += (_, c) => ToggleFavorite(c);
            _welcomePreviewRowsPanel.Controls.Add(row);
        }
    }

    private void BuildHomeView()
    {
        _homeViewPanel.Dock = DockStyle.Fill;
        _homeViewPanel.BackColor = TallyTheme.Canvas;
        _homeViewPanel.Padding = new Padding(36, 28, 36, 28);
        _homeViewPanel.AutoScroll = true;

        // Header Row
        TableLayoutPanel headerRow = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 18)
        };
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        headerRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        FlowLayoutPanel titleStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        _homeEyebrowLabel.Font = TallyTheme.EyebrowFont;
        _homeEyebrowLabel.ForeColor = TallyTheme.InkSecondary;
        _homeEyebrowLabel.AutoSize = true;
        _homeEyebrowLabel.UseMnemonic = false;
        _homeEyebrowLabel.Padding = new Padding(0, 0, 0, 4);

        _homeTitleLabel.Font = TallyTheme.HeroTitleFont;
        _homeTitleLabel.ForeColor = TallyTheme.InkPrimary;
        _homeTitleLabel.AutoSize = true;
        _homeTitleLabel.UseMnemonic = false;
        _homeTitleLabel.Padding = new Padding(0, 0, 0, 4);

        titleStack.Controls.Add(_homeEyebrowLabel);
        titleStack.Controls.Add(_homeTitleLabel);

        PillButton homeAddButton = new()
        {
            Text = "+  Add a new record",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 16,
            AutoSize = true,
            MinimumSize = new Size(190, 44),
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom
        };
        homeAddButton.Click += (_, _) => OpenAddContactDialog();

        headerRow.Controls.Add(titleStack, 0, 0);
        headerRow.Controls.Add(homeAddButton, 1, 0);

        // Two-column Desktop Bento Grid
        TableLayoutPanel bentoGrid = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent
        };
        bentoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54f));
        bentoGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46f));
        bentoGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        // Left Column: Hero Card + Quick Search + Tip Card
        TableLayoutPanel leftCol = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 3,
            Padding = new Padding(0, 0, 18, 0),
            BackColor = Color.Transparent
        };
        leftCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        leftCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        leftCol.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _homeHeroCard.CornerRadius = 22;
        _homeHeroCard.FillColor = TallyTheme.Lavender;
        _homeHeroCard.BorderThickness = 0f;
        _homeHeroCard.Dock = DockStyle.Top;
        _homeHeroCard.AutoSize = true;
        _homeHeroCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _homeHeroCard.Padding = new Padding(26);
        _homeHeroCard.Margin = new Padding(0, 0, 0, 16);

        _homeQuickSearchInput.ShowSearchIcon = true;
        _homeQuickSearchInput.ShowClearButton = true;
        _homeQuickSearchInput.PlaceholderText = "Search name, number or email";
        _homeQuickSearchInput.Dock = DockStyle.Top;
        _homeQuickSearchInput.Height = 46;
        _homeQuickSearchInput.Margin = new Padding(0, 0, 0, 16);
        _homeQuickSearchInput.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                JumpToRecordsSearch(_homeQuickSearchInput.TextValue);
            }
        };

        RoundedPanel tipCard = new()
        {
            CornerRadius = 18,
            FillColor = TallyTheme.LavenderSoft,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(22, 18, 22, 20)
        };

        FlowLayoutPanel tipStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label tipEyebrow = TallyAssets.CreateWrappedLabel(
            "QUICK SEARCH & PRIVACY",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 0, 0, 6));

        Label tipTitle = TallyAssets.CreateWrappedLabel(
            "A name is only the beginning.",
            TallyTheme.CardTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 6));

        Label tipBody = TallyAssets.CreateWrappedLabel(
            "Press Enter in the search box above to jump straight to matching names, phone digits, or email fragments. Everything stays in your local JSON repository.",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0));

        tipCard.SizeChanged += (_, _) =>
        {
            int maxW = Math.Max(200, tipCard.ClientSize.Width - tipCard.Padding.Horizontal - 6);
            tipEyebrow.MaximumSize = new Size(maxW, 0);
            tipTitle.MaximumSize = new Size(maxW, 0);
            tipBody.MaximumSize = new Size(maxW, 0);
        };

        tipStack.Controls.Add(tipEyebrow);
        tipStack.Controls.Add(tipTitle);
        tipStack.Controls.Add(tipBody);
        tipCard.Controls.Add(tipStack);

        leftCol.Controls.Add(_homeHeroCard, 0, 0);
        leftCol.Controls.Add(_homeQuickSearchInput, 0, 1);
        leftCol.Controls.Add(tipCard, 0, 2);

        // Right Column: Recently Added Card
        RoundedPanel recentCard = new()
        {
            Dock = DockStyle.Fill,
            CornerRadius = 22,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            MinimumSize = new Size(320, 440),
            Padding = new Padding(24, 20, 24, 20)
        };

        TableLayoutPanel recentHeader = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 10)
        };
        recentHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        recentHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        recentHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label recentTitle = TallyAssets.CreateWrappedLabel(
            "Recently added",
            TallyTheme.SectionTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0));
        recentTitle.Anchor = AnchorStyles.Left;

        LinkLabel viewAllLink = new()
        {
            Text = "View all ›",
            Font = TallyTheme.SmallBoldFont,
            LinkColor = TallyTheme.InkPrimary,
            ActiveLinkColor = TallyTheme.BorderFocus,
            VisitedLinkColor = TallyTheme.InkPrimary,
            LinkBehavior = LinkBehavior.HoverUnderline,
            AutoSize = true,
            UseMnemonic = false,
            Anchor = AnchorStyles.Right
        };
        viewAllLink.LinkClicked += (_, _) => SwitchView(AppView.Records);

        recentHeader.Controls.Add(recentTitle, 0, 0);
        recentHeader.Controls.Add(viewAllLink, 1, 0);

        _homeRecentListPanel.Dock = DockStyle.Fill;
        _homeRecentListPanel.FlowDirection = FlowDirection.TopDown;
        _homeRecentListPanel.WrapContents = false;
        _homeRecentListPanel.AutoScroll = true;
        _homeRecentListPanel.BackColor = Color.Transparent;
        _homeRecentListPanel.Resize += (_, _) =>
        {
            int w = Math.Max(200, _homeRecentListPanel.ClientSize.Width - 6);
            foreach (Control ctrl in _homeRecentListPanel.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.MaximumSize = new Size(w, 0);
                }
                else
                {
                    ctrl.Width = w;
                }
            }
        };

        recentCard.Controls.Add(_homeRecentListPanel);
        recentCard.Controls.Add(recentHeader);

        bentoGrid.Controls.Add(leftCol, 0, 0);
        bentoGrid.Controls.Add(recentCard, 1, 0);

        _homeViewPanel.Controls.Add(bentoGrid);
        _homeViewPanel.Controls.Add(headerRow);
    }

    private void RefreshHomeView()
    {
        int count = _manager.Count;
        _homeEyebrowLabel.Text = count == 0 ? "YOUR REPOSITORY · 0 RECORDS" : "TALLY'S CONTACT REPOSITORY";
        _homeTitleLabel.Text = count == 0 ? "A fresh start." : "A little more connected.";

        ClearAndDisposeControls(_homeHeroCard);
        int maxContentWidth = Math.Max(260, _homeHeroCard.ClientSize.Width - _homeHeroCard.Padding.Horizontal - 8);
        if (maxContentWidth < 300)
        {
            maxContentWidth = 420;
        }

        FlowLayoutPanel heroStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        if (count == 0)
        {
            Label emptyEyebrow = TallyAssets.CreateWrappedLabel(
                "EVERY CONNECTION STARTS SOMEWHERE",
                TallyTheme.EyebrowFont,
                TallyTheme.InkSecondary,
                maxWidth: maxContentWidth,
                padding: new Padding(0, 0, 0, 8));

            Label emptyTitle = TallyAssets.CreateWrappedLabel(
                "Your first record belongs here.",
                TallyTheme.PageTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: maxContentWidth,
                padding: new Padding(0, 0, 0, 8));

            Label emptyBody = TallyAssets.CreateWrappedLabel(
                "Keep a name, a number and the little details you don't want to forget.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: maxContentWidth,
                padding: new Padding(0, 0, 0, 18));

            PillButton firstRecordBtn = new()
            {
                Text = "+  Add your first record",
                Variant = PillButtonVariant.PrimaryDark,
                CornerRadius = 16,
                AutoSize = true,
                MinimumSize = new Size(220, 44)
            };
            firstRecordBtn.Click += (_, _) => OpenAddContactDialog();

            heroStack.Controls.Add(emptyEyebrow);
            heroStack.Controls.Add(emptyTitle);
            heroStack.Controls.Add(emptyBody);
            heroStack.Controls.Add(firstRecordBtn);
            _homeHeroCard.Controls.Add(heroStack);
        }
        else
        {
            TableLayoutPanel topMeta = new()
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Width = maxContentWidth,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 10)
            };
            topMeta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            topMeta.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            Label heroEyebrow = TallyAssets.CreateWrappedLabel(
                "YOUR REPOSITORY",
                TallyTheme.EyebrowFont,
                TallyTheme.InkSecondary,
                padding: new Padding(0, 4, 0, 0));
            heroEyebrow.Anchor = AnchorStyles.Left;

            Label bookGlyph = new()
            {
                Text = "📒",
                Font = BookGlyphFont,
                ForeColor = TallyTheme.InkPrimary,
                AutoSize = true,
                Anchor = AnchorStyles.Right
            };

            topMeta.Controls.Add(heroEyebrow, 0, 0);
            topMeta.Controls.Add(bookGlyph, 1, 0);

            FlowLayoutPanel statRow = new()
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 18)
            };

            Label bigCount = new()
            {
                Text = count.ToString(),
                Font = TallyTheme.StatHugeFont,
                ForeColor = TallyTheme.InkPrimary,
                AutoSize = true,
                UseMnemonic = false,
                Margin = new Padding(0, 0, 14, 0)
            };

            Label countCopy = TallyAssets.CreateWrappedLabel(
                count == 1 ? "person worth\nkeeping close." : "people worth\nkeeping close.",
                TallyTheme.SectionTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: 260,
                padding: new Padding(0, 8, 0, 0));

            statRow.Controls.Add(bigCount);
            statRow.Controls.Add(countCopy);

            TableLayoutPanel bottomRow = new()
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Width = maxContentWidth,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent
            };
            bottomRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            bottomRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            Label savedLine = TallyAssets.CreateWrappedLabel(
                "✓  All changes saved on this device",
                TallyTheme.SmallFont,
                TallyTheme.InkSecondary,
                padding: new Padding(0, 8, 8, 0));
            savedLine.Anchor = AnchorStyles.Left;

            PillButton browseButton = new()
            {
                Text = "Open records →",
                Variant = PillButtonVariant.OutlineWhite,
                CornerRadius = 14,
                AutoSize = true,
                MinimumSize = new Size(148, 38),
                Anchor = AnchorStyles.Right
            };
            browseButton.Click += (_, _) => SwitchView(AppView.Records);

            bottomRow.Controls.Add(savedLine, 0, 0);
            bottomRow.Controls.Add(browseButton, 1, 0);

            heroStack.Controls.Add(topMeta);
            heroStack.Controls.Add(statRow);
            heroStack.Controls.Add(bottomRow);
            _homeHeroCard.Controls.Add(heroStack);
        }

        ClearAndDisposeControls(_homeRecentListPanel);
        IReadOnlyList<Contact> recent = _manager.GetRecentlyAddedContacts(6);
        int rowWidth = Math.Max(220, _homeRecentListPanel.ClientSize.Width - 6);

        if (recent.Count == 0)
        {
            Label emptyHeadline = TallyAssets.CreateWrappedLabel(
                "Made for your own little world.",
                TallyTheme.BodyBoldFont,
                TallyTheme.InkPrimary,
                maxWidth: rowWidth,
                padding: new Padding(0, 14, 0, 6));

            Label emptySub = TallyAssets.CreateWrappedLabel(
                "Your records stay on this device. No account or internet connection needed.",
                TallyTheme.SmallFont,
                TallyTheme.InkSecondary,
                maxWidth: rowWidth,
                padding: new Padding(0));

            _homeRecentListPanel.Controls.Add(emptyHeadline);
            _homeRecentListPanel.Controls.Add(emptySub);
            return;
        }

        for (int i = 0; i < recent.Count; i++)
        {
            Contact contact = recent[i];
            ContactRowControl row = new(contact, showEmailHint: false, showDivider: i < recent.Count - 1)
            {
                Width = rowWidth
            };
            row.ContactSelected += (_, c) =>
            {
                _selectedContactId = c.Id;
                SwitchView(AppView.Records);
            };
            row.FavoriteToggled += (_, c) => ToggleFavorite(c);
            _homeRecentListPanel.Controls.Add(row);
        }
    }

    private void JumpToRecordsSearch(string query)
    {
        _searchQuery = query;
        SyncSearchInputs(query);
        SwitchView(AppView.Records);
        _recordsSearchInput.FocusInput();
    }

    private void BuildRecordsView()
    {
        _recordsViewPanel.Dock = DockStyle.Fill;
        _recordsViewPanel.BackColor = TallyTheme.Canvas;
        _recordsViewPanel.Padding = new Padding(36, 28, 36, 28);

        // Top Header + Search + Actions
        TableLayoutPanel topBar = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 8)
        };
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        topBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        topBar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        FlowLayoutPanel titleStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        _recordsEyebrowLabel.Text = "YOUR REPOSITORY";
        _recordsEyebrowLabel.Font = TallyTheme.EyebrowFont;
        _recordsEyebrowLabel.ForeColor = TallyTheme.InkSecondary;
        _recordsEyebrowLabel.AutoSize = true;
        _recordsEyebrowLabel.UseMnemonic = false;
        _recordsEyebrowLabel.Padding = new Padding(0, 0, 0, 4);

        _recordsTitleLabel.Text = "Your records";
        _recordsTitleLabel.Font = TallyTheme.HeroTitleFont;
        _recordsTitleLabel.ForeColor = TallyTheme.InkPrimary;
        _recordsTitleLabel.AutoSize = true;
        _recordsTitleLabel.UseMnemonic = false;
        _recordsTitleLabel.Padding = new Padding(0, 0, 0, 4);

        titleStack.Controls.Add(_recordsEyebrowLabel);
        titleStack.Controls.Add(_recordsTitleLabel);

        FlowLayoutPanel actionCluster = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Right | AnchorStyles.Bottom,
            Padding = new Padding(0, 8, 0, 0)
        };

        _recordsSearchInput.ShowSearchIcon = true;
        _recordsSearchInput.ShowClearButton = true;
        _recordsSearchInput.PlaceholderText = "Search name, number or email";
        _recordsSearchInput.Size = new Size(270, 44);
        _recordsSearchInput.Margin = new Padding(0, 0, 8, 0);
        _recordsSearchInput.TextValueChanged += (_, _) =>
        {
            if (_suppressSearchEvents)
            {
                return;
            }

            _searchQuery = _recordsSearchInput.TextValue;
            RenderRecordsMasterList();
            RenderRecordDetailPane();
        };
        _recordsSearchInput.ClearClicked += (_, _) => ClearRecordsSearch();

        _clearSearchButton.Text = "Clear Search";
        _clearSearchButton.Variant = PillButtonVariant.OutlineWhite;
        _clearSearchButton.CornerRadius = 14;
        _clearSearchButton.AutoSize = true;
        _clearSearchButton.MinimumSize = new Size(116, 44);
        _clearSearchButton.Margin = new Padding(0, 0, 8, 0);
        _clearSearchButton.Click += (_, _) => ClearRecordsSearch();

        PillButton addContactButton = new()
        {
            Text = "+  Add Contact",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(150, 44),
            Margin = new Padding(0)
        };
        addContactButton.Click += (_, _) => OpenAddContactDialog();

        actionCluster.Controls.Add(_recordsSearchInput);
        actionCluster.Controls.Add(_clearSearchButton);
        actionCluster.Controls.Add(addContactButton);

        topBar.Controls.Add(titleStack, 0, 0);
        topBar.Controls.Add(actionCluster, 1, 0);

        // Sub-toolbar: Count pill + sort caption + List/Table view toggle
        TableLayoutPanel subBar = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 12)
        };
        subBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        subBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        subBar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        FlowLayoutPanel subLeft = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Left
        };

        _recordsCountPill.Font = TallyTheme.SmallBoldFont;
        _recordsCountPill.BackColor = TallyTheme.InkPrimary;
        _recordsCountPill.ForeColor = Color.White;
        _recordsCountPill.AutoSize = true;
        _recordsCountPill.UseMnemonic = false;
        _recordsCountPill.Padding = new Padding(12, 5, 12, 5);
        _recordsCountPill.Margin = new Padding(0, 0, 12, 0);

        _recordsSortCaption.Text = "Sorted A–Z";
        _recordsSortCaption.Font = TallyTheme.SmallFont;
        _recordsSortCaption.ForeColor = TallyTheme.InkSecondary;
        _recordsSortCaption.AutoSize = true;
        _recordsSortCaption.UseMnemonic = false;
        _recordsSortCaption.Padding = new Padding(0, 5, 0, 5);

        subLeft.Controls.Add(_recordsCountPill);
        subLeft.Controls.Add(_recordsSortCaption);

        FlowLayoutPanel toggleGroup = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Right
        };

        _listModeButton.Text = "List";
        _listModeButton.CornerRadius = 12;
        _listModeButton.AutoSize = true;
        _listModeButton.MinimumSize = new Size(74, 32);
        _listModeButton.Margin = new Padding(0, 0, 8, 0);
        _listModeButton.Click += (_, _) => SetRecordsDisplayMode(RecordsDisplayMode.GroupedList);

        _tableModeButton.Text = "Table";
        _tableModeButton.CornerRadius = 12;
        _tableModeButton.AutoSize = true;
        _tableModeButton.MinimumSize = new Size(78, 32);
        _tableModeButton.Margin = new Padding(0);
        _tableModeButton.Click += (_, _) => SetRecordsDisplayMode(RecordsDisplayMode.Table);

        toggleGroup.Controls.Add(_listModeButton);
        toggleGroup.Controls.Add(_tableModeButton);

        // Export button — sits between sort caption and view-toggle group
        PillButton exportButton = new()
        {
            Text = "↓ Export",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 12,
            AutoSize = true,
            MinimumSize = new Size(90, 32),
            Margin = new Padding(0, 0, 10, 0),
            Anchor = AnchorStyles.Right
        };
        exportButton.Click += (_, _) => ExportContacts();

        // Right cluster: Export + List/Table toggle
        FlowLayoutPanel rightCluster = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            BackColor = Color.Transparent,
            Anchor = AnchorStyles.Right
        };
        rightCluster.Controls.Add(exportButton);
        rightCluster.Controls.Add(toggleGroup);

        subBar.Controls.Add(subLeft, 0, 0);
        subBar.Controls.Add(rightCluster, 1, 0);

        // Split Master-Detail Body
        TableLayoutPanel splitLayout = new()
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 4, 0, 0)
        };
        splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
        splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
        splitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

        RoundedPanel masterCard = new()
        {
            Dock = DockStyle.Fill,
            CornerRadius = 22,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(14),
            Margin = new Padding(0, 0, 14, 0)
        };

        _masterContentPanel.Dock = DockStyle.Fill;
        _masterContentPanel.BackColor = Color.Transparent;
        _masterContentPanel.AutoScroll = true;
        masterCard.Controls.Add(_masterContentPanel);

        _detailContentPanel.Dock = DockStyle.Fill;
        _detailContentPanel.BackColor = Color.Transparent;
        _detailContentPanel.Padding = new Padding(6, 0, 6, 8);
        _detailContentPanel.AutoScroll = true;
        _detailContentPanel.Resize += (_, _) => UpdateDetailPaneWrapping();

        splitLayout.Controls.Add(masterCard, 0, 0);
        splitLayout.Controls.Add(_detailContentPanel, 1, 0);

        _recordsViewPanel.Controls.Add(splitLayout);
        _recordsViewPanel.Controls.Add(subBar);
        _recordsViewPanel.Controls.Add(topBar);

        UpdateDisplayModeButtons();
    }

    private void ClearRecordsSearch()
    {
        _searchQuery = string.Empty;
        SyncSearchInputs(string.Empty);
        RenderRecordsMasterList();
        RenderRecordDetailPane();
        _recordsSearchInput.FocusInput();
    }

    private void SetRecordsDisplayMode(RecordsDisplayMode mode)
    {
        if (_recordsDisplayMode == mode)
        {
            return;
        }

        _recordsDisplayMode = mode;
        UpdateDisplayModeButtons();
        RenderRecordsMasterList();
    }

    private void UpdateDisplayModeButtons()
    {
        _listModeButton.Variant = _recordsDisplayMode == RecordsDisplayMode.GroupedList
            ? PillButtonVariant.PrimaryDark
            : PillButtonVariant.OutlineWhite;
        _tableModeButton.Variant = _recordsDisplayMode == RecordsDisplayMode.Table
            ? PillButtonVariant.PrimaryDark
            : PillButtonVariant.OutlineWhite;
    }

    private void RenderRecordsMasterList()
    {
        bool isSearching = !string.IsNullOrWhiteSpace(_searchQuery);
        IReadOnlyList<Contact> displayed = _showFavoritesOnly
            ? _manager.GetFavoriteContacts(_searchQuery)
            : isSearching
                ? _manager.SearchContacts(_searchQuery)
                : _manager.GetAllContacts();

        _recordsEyebrowLabel.Text = _showFavoritesOnly ? "YOUR FAVORITES" : isSearching ? "SEARCH RECORDS" : "YOUR REPOSITORY";
        _recordsTitleLabel.Text = _showFavoritesOnly ? "Favorite people" : isSearching ? "Find your people" : "Your records";
        _recordsCountPill.Text = _showFavoritesOnly
            ? $"{displayed.Count} favorite{(displayed.Count == 1 ? string.Empty : "s")}"
            : isSearching ? $"{displayed.Count} matching" : $"All records · {displayed.Count}";
        _recordsSortCaption.Text = _showFavoritesOnly
            ? "Saved for quick access"
            : isSearching
            ? "Matches in name, phone number or email"
            : "Sorted A–Z";
        _clearSearchButton.Enabled = isSearching;

        if (_selectedContactId.HasValue && displayed.All(c => c.Id != _selectedContactId.Value))
        {
            _selectedContactId = displayed.Count > 0 ? displayed[0].Id : null;
        }
        else if (!_selectedContactId.HasValue && displayed.Count > 0)
        {
            _selectedContactId = displayed[0].Id;
        }

        _masterContentPanel.SuspendLayout();
        ClearAndDisposeControls(_masterContentPanel);
        _contactsGrid = null;

        if (displayed.Count == 0)
        {
            RenderMasterEmptyState(isSearching, _showFavoritesOnly);
            _masterContentPanel.ResumeLayout();
            return;
        }

        if (_recordsDisplayMode == RecordsDisplayMode.Table)
        {
            RenderMasterTable(displayed);
        }
        else
        {
            RenderMasterGroupedList(displayed, isSearching);
        }

        _masterContentPanel.ResumeLayout();
    }

    private void RenderMasterEmptyState(bool isSearching, bool isFavoritesView)
    {
        int maxW = Math.Max(260, _masterContentPanel.ClientSize.Width - 52);

        RoundedPanel card = new()
        {
            CornerRadius = 18,
            FillColor = TallyTheme.Lavender,
            BorderThickness = 0f,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(24)
        };

        FlowLayoutPanel stack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        if (isFavoritesView && !isSearching)
        {
            Label eyebrow = TallyAssets.CreateWrappedLabel(
                "KEEP YOUR CLOSEST PEOPLE NEAR",
                TallyTheme.EyebrowFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));

            Label title = TallyAssets.CreateWrappedLabel(
                "No favorites yet.",
                TallyTheme.PageTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));

            Label subtitle = TallyAssets.CreateWrappedLabel(
                "Tap the star beside any contact to save them here for quick access.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 18));

            PillButton browseBtn = new()
            {
                Text = "Browse all contacts",
                Variant = PillButtonVariant.PrimaryDark,
                CornerRadius = 14,
                AutoSize = true,
                MinimumSize = new Size(176, 42)
            };
            browseBtn.Click += (_, _) => SwitchView(AppView.Records);

            stack.Controls.Add(eyebrow);
            stack.Controls.Add(title);
            stack.Controls.Add(subtitle);
            stack.Controls.Add(browseBtn);
        }
        else if (isSearching)
        {
            string queryLabel = _searchQuery.Trim();
            Label eyebrow = TallyAssets.CreateWrappedLabel(
                "🔍  NOT FOUND, NOT FORGOTTEN",
                TallyTheme.EyebrowFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));

            Label title = TallyAssets.CreateWrappedLabel(
                $"No \"{queryLabel}\". Yet.",
                TallyTheme.PageTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));

            Label subtitle = TallyAssets.CreateWrappedLabel(
                "Try another name, phone number or email. Or make room for someone new.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 18));

            FlowLayoutPanel buttons = new()
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = Color.Transparent
            };

            PillButton clearBtn = new()
            {
                Text = "Clear search",
                Variant = PillButtonVariant.PrimaryDark,
                CornerRadius = 14,
                AutoSize = true,
                MinimumSize = new Size(140, 42),
                Margin = new Padding(0, 0, 10, 8)
            };
            clearBtn.Click += (_, _) => ClearRecordsSearch();

            PillButton addBtn = new()
            {
                Text = "+  Add a new record",
                Variant = PillButtonVariant.OutlineWhite,
                CornerRadius = 14,
                AutoSize = true,
                MinimumSize = new Size(176, 42),
                Margin = new Padding(0, 0, 0, 8)
            };
            addBtn.Click += (_, _) => OpenAddContactDialog();

            buttons.Controls.Add(clearBtn);
            buttons.Controls.Add(addBtn);

            stack.Controls.Add(eyebrow);
            stack.Controls.Add(title);
            stack.Controls.Add(subtitle);
            stack.Controls.Add(buttons);
        }
        else
        {
            Label eyebrow = TallyAssets.CreateWrappedLabel(
                "EVERY CONNECTION STARTS SOMEWHERE",
                TallyTheme.EyebrowFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));

            Label title = TallyAssets.CreateWrappedLabel(
                "Your first record belongs here.",
                TallyTheme.PageTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));

            Label subtitle = TallyAssets.CreateWrappedLabel(
                "Keep a name, a number and the little details you don't want to forget.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 18));

            PillButton firstBtn = new()
            {
                Text = "+  Add your first record",
                Variant = PillButtonVariant.PrimaryDark,
                CornerRadius = 14,
                AutoSize = true,
                MinimumSize = new Size(216, 44)
            };
            firstBtn.Click += (_, _) => OpenAddContactDialog();

            stack.Controls.Add(eyebrow);
            stack.Controls.Add(title);
            stack.Controls.Add(subtitle);
            stack.Controls.Add(firstBtn);
        }

        card.Controls.Add(stack);
        _masterContentPanel.Controls.Add(card);
    }

    private void RenderMasterGroupedList(IReadOnlyList<Contact> contacts, bool isSearching)
    {
        FlowLayoutPanel stack = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        int GetRowWidth() => Math.Max(260, _masterContentPanel.ClientSize.Width - 22);

        stack.Resize += (_, _) =>
        {
            int w = GetRowWidth();
            foreach (Control ctrl in stack.Controls)
            {
                ctrl.Width = w;
            }
        };

        string? currentLetter = null;
        int initialWidth = GetRowWidth();

        for (int i = 0; i < contacts.Count; i++)
        {
            Contact contact = contacts[i];
            if (!isSearching)
            {
                string letter = contact.InitialLetter;
                if (!string.Equals(letter, currentLetter, StringComparison.Ordinal))
                {
                    currentLetter = letter;
                    RoundedPanel letterStrip = new()
                    {
                        CornerRadius = 8,
                        FillColor = TallyTheme.LavenderSoft,
                        BorderThickness = 0f,
                        Size = new Size(initialWidth, 28),
                        Margin = new Padding(0, i == 0 ? 0 : 8, 0, 4)
                    };

                    Label letterLabel = new()
                    {
                        Text = letter,
                        Font = TallyTheme.SmallBoldFont,
                        ForeColor = TallyTheme.InkPrimary,
                        Dock = DockStyle.Fill,
                        UseMnemonic = false,
                        Padding = new Padding(12, 0, 0, 0),
                        TextAlign = ContentAlignment.MiddleLeft
                    };
                    letterStrip.Controls.Add(letterLabel);
                    stack.Controls.Add(letterStrip);
                }
            }

            bool isLastInSection = i == contacts.Count - 1 ||
                                   (!isSearching && contacts[i + 1].InitialLetter != contact.InitialLetter);

            ContactRowControl row = new(contact, showEmailHint: true, showDivider: !isLastInSection)
            {
                Width = initialWidth,
                IsSelected = _selectedContactId == contact.Id
            };
            row.ContactSelected += (_, selected) => SelectContact(selected.Id);
            row.ContactDoubleClicked += (_, selected) => OpenEditContactDialog(selected);
            row.FavoriteToggled += (_, selected) => ToggleFavorite(selected);

            stack.Controls.Add(row);
        }

        if (isSearching)
        {
            RoundedPanel tipCard = new()
            {
                CornerRadius = 14,
                FillColor = TallyTheme.LavenderSoft,
                BorderThickness = 0f,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Width = initialWidth,
                Margin = new Padding(0, 14, 0, 4),
                Padding = new Padding(16, 12, 16, 14)
            };

            FlowLayoutPanel tipInner = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            Label tipTitle = TallyAssets.CreateWrappedLabel(
                "A name is only the beginning.",
                TallyTheme.SmallBoldFont,
                TallyTheme.InkPrimary,
                maxWidth: Math.Max(200, initialWidth - 36),
                padding: new Padding(0, 0, 0, 4));

            Label tipSub = TallyAssets.CreateWrappedLabel(
                "You can also search with a few digits or part of an email address.",
                TallyTheme.SmallFont,
                TallyTheme.InkSecondary,
                maxWidth: Math.Max(200, initialWidth - 36),
                padding: new Padding(0));

            tipInner.Controls.Add(tipTitle);
            tipInner.Controls.Add(tipSub);
            tipCard.Controls.Add(tipInner);
            stack.Controls.Add(tipCard);
        }

        _masterContentPanel.Controls.Add(stack);
    }

    private void RenderMasterTable(IReadOnlyList<Contact> contacts)
    {
        DataGridView grid = new()
        {
            Dock = DockStyle.Fill,
            BackgroundColor = TallyTheme.Surface,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = TallyTheme.Divider,
            RowHeadersVisible = false,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            ReadOnly = true,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
            EnableHeadersVisualStyles = false,
            RowTemplate = { Height = 46 },
            ColumnHeadersHeight = 40,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        };

        grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = TallyTheme.LavenderSoft,
            ForeColor = TallyTheme.InkPrimary,
            Font = TallyTheme.SmallBoldFont,
            Padding = new Padding(10, 0, 10, 0),
            SelectionBackColor = TallyTheme.LavenderSoft,
            SelectionForeColor = TallyTheme.InkPrimary
        };

        grid.DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = TallyTheme.Surface,
            ForeColor = TallyTheme.InkPrimary,
            Font = TallyTheme.BodyFont,
            Padding = new Padding(10, 0, 10, 0),
            SelectionBackColor = TallyTheme.LavenderSelected,
            SelectionForeColor = TallyTheme.InkPrimary
        };

        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "FullName",
            HeaderText = "Full Name",
            FillWeight = 34
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PhoneNumber",
            HeaderText = "Phone Number",
            FillWeight = 30
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Email",
            HeaderText = "Email",
            FillWeight = 34
        });
        grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Favorite",
            HeaderText = "★",
            FillWeight = 8,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        grid.Columns["Favorite"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        grid.Columns["Favorite"].DefaultCellStyle.Font = FavoriteTableFont;

        int selectedRowIndex = -1;
        for (int i = 0; i < contacts.Count; i++)
        {
            Contact contact = contacts[i];
            int rowIdx = grid.Rows.Add(
                contact.FullName,
                contact.PhoneNumber,
                string.IsNullOrWhiteSpace(contact.Email) ? "—" : contact.Email,
                contact.IsFavorite ? "★" : "☆");
            grid.Rows[rowIdx].Tag = contact.Id;
            grid.Rows[rowIdx].Cells["Favorite"].Style.ForeColor = contact.IsFavorite
                ? TallyTheme.LavenderHover
                : TallyTheme.InkTertiary;

            if (_selectedContactId == contact.Id)
            {
                selectedRowIndex = rowIdx;
            }
        }

        if (selectedRowIndex >= 0)
        {
            grid.ClearSelection();
            grid.Rows[selectedRowIndex].Selected = true;
            grid.CurrentCell = grid.Rows[selectedRowIndex].Cells[0];
        }

        grid.SelectionChanged += (_, _) =>
        {
            if (grid.SelectedRows.Count > 0 && grid.SelectedRows[0].Tag is Guid id && id != _selectedContactId)
            {
                _selectedContactId = id;
                RenderRecordDetailPane();
            }
        };

        grid.CellDoubleClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && grid.Rows[e.RowIndex].Tag is Guid id)
            {
                Contact? contact = _manager.GetContactById(id);
                if (contact is not null)
                {
                    OpenEditContactDialog(contact);
                }
            }
        };

        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Favorite" &&
                grid.Rows[e.RowIndex].Tag is Guid id)
            {
                Contact? contact = _manager.GetContactById(id);
                if (contact is not null)
                {
                    ToggleFavorite(contact);
                }
            }
        };

        _contactsGrid = grid;
        _masterContentPanel.Controls.Add(grid);
    }

    private void SelectContact(Guid id)
    {
        _selectedContactId = id;

        foreach (Control container in _masterContentPanel.Controls)
        {
            if (container is FlowLayoutPanel stack)
            {
                foreach (Control child in stack.Controls)
                {
                    if (child is ContactRowControl row)
                    {
                        row.IsSelected = row.Contact.Id == id;
                    }
                }
            }
        }

        RenderRecordDetailPane();
    }

    private int GetDetailInnerWidth()
    {
        int paneWidth = _detailContentPanel.ClientSize.Width;
        if (paneWidth <= 100)
        {
            paneWidth = 440;
        }
        return Math.Max(260, paneWidth - 68);
    }

    private void UpdateDetailPaneWrapping()
    {
        int maxW = GetDetailInnerWidth();
        UpdateMaximumWidthRecursive(_detailContentPanel, maxW);
    }

    private static void UpdateMaximumWidthRecursive(Control root, int maxW)
    {
        foreach (Control child in root.Controls)
        {
            if (child is Label lbl && lbl.Tag as string == "wrappable")
            {
                lbl.MaximumSize = new Size(maxW, 0);
            }
            if (child.HasChildren)
            {
                UpdateMaximumWidthRecursive(child, maxW);
            }
        }
    }

    private void RenderRecordDetailPane()
    {
        _detailContentPanel.SuspendLayout();
        ClearAndDisposeControls(_detailContentPanel);

        int maxW = GetDetailInnerWidth();

        Contact? selected = _selectedContactId.HasValue
            ? _manager.GetContactById(_selectedContactId.Value)
            : null;

        if (selected is null)
        {
            RoundedPanel emptyDetail = new()
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                CornerRadius = 22,
                FillColor = TallyTheme.LavenderSoft,
                BorderColor = TallyTheme.BorderSubtle,
                BorderThickness = 1f,
                Padding = new Padding(28)
            };

            FlowLayoutPanel emptyStack = new()
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.Transparent
            };

            Label emptyEyebrow = TallyAssets.CreateWrappedLabel(
                "RECORD DETAILS",
                TallyTheme.EyebrowFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));
            emptyEyebrow.Tag = "wrappable";

            Label emptyTitle = TallyAssets.CreateWrappedLabel(
                _manager.Count == 0 ? "No records yet." : "Select a contact",
                TallyTheme.PageTitleFont,
                TallyTheme.InkPrimary,
                maxWidth: maxW,
                padding: new Padding(0, 0, 0, 8));
            emptyTitle.Tag = "wrappable";

            Label emptyDesc = TallyAssets.CreateWrappedLabel(
                _manager.Count == 0
                    ? "Create your first contact record using the + Add Contact button above."
                    : "Choose a person from the list to inspect their full details, copy contact info, edit, or delete.",
                TallyTheme.BodyFont,
                TallyTheme.InkSecondary,
                maxWidth: maxW,
                padding: new Padding(0));
            emptyDesc.Tag = "wrappable";

            emptyStack.Controls.Add(emptyEyebrow);
            emptyStack.Controls.Add(emptyTitle);
            emptyStack.Controls.Add(emptyDesc);
            emptyDetail.Controls.Add(emptyStack);
            _detailContentPanel.Controls.Add(emptyDetail);
            _detailContentPanel.ResumeLayout();
            return;
        }

        int orderNumber = _manager.GetDisplayOrderNumber(selected.Id);

        // 1. Lavender Personal Record Hero Card (Screens 08 & 09)
        RoundedPanel heroCard = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 22,
            FillColor = TallyTheme.Lavender,
            BorderThickness = 0f,
            Padding = new Padding(24, 18, 24, 20)
        };

        FlowLayoutPanel heroStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        TableLayoutPanel heroHeader = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = maxW,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, 8)
        };
        heroHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        heroHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Label recordEyebrow = TallyAssets.CreateWrappedLabel(
            "PERSONAL RECORD",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0));
        recordEyebrow.Anchor = AnchorStyles.Left;

        Label orderBadge = TallyAssets.CreateWrappedLabel(
            $"NO. {orderNumber:000}",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0));
        orderBadge.Anchor = AnchorStyles.Right;

        heroHeader.Controls.Add(recordEyebrow, 0, 0);
        heroHeader.Controls.Add(orderBadge, 1, 0);

        Label nameLabel = TallyAssets.CreateWrappedLabel(
            selected.FullName,
            TallyTheme.HeroTitleFont,
            TallyTheme.InkPrimary,
            maxWidth: maxW,
            padding: new Padding(0, 2, 0, 6));
        nameLabel.Tag = "wrappable";

        Label phoneLabel = TallyAssets.CreateWrappedLabel(
            selected.PhoneNumber,
            TallyTheme.SectionTitleFont,
            TallyTheme.InkSecondary,
            maxWidth: maxW,
            padding: new Padding(0, 0, 0, 16));
        phoneLabel.Tag = "wrappable";

        FlowLayoutPanel heroButtons = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent
        };

        PillButton callButton = new()
        {
            Text = "📞  Call / Copy",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(154, 42),
            Margin = new Padding(0, 0, 10, 4)
        };
        callButton.Click += (_, _) => CopyToClipboardWithToast(selected.PhoneNumber, "Phone copied");

        PillButton emailButton = new()
        {
            Text = "✉  Email",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(128, 42),
            Margin = new Padding(0, 0, 0, 4),
            Enabled = !string.IsNullOrWhiteSpace(selected.Email)
        };
        emailButton.Click += (_, _) => CopyToClipboardWithToast(selected.Email, "Email copied");

        heroButtons.Controls.Add(callButton);
        heroButtons.Controls.Add(emailButton);

        heroStack.Controls.Add(heroHeader);
        heroStack.Controls.Add(nameLabel);
        heroStack.Controls.Add(phoneLabel);
        heroStack.Controls.Add(heroButtons);
        heroCard.Controls.Add(heroStack);

        // 2. White Metadata Card (Email, Address, Notes)
        RoundedPanel detailsCard = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 22,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(24, 18, 24, 16)
        };

        FlowLayoutPanel detailsStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        AddDetailField(detailsStack, "EMAIL", string.IsNullOrWhiteSpace(selected.Email) ? "Not provided" : selected.Email, maxW);
        AddDetailField(detailsStack, "GENDER", string.IsNullOrWhiteSpace(selected.Gender) ? "Not provided" : selected.Gender, maxW);
        AddDetailField(detailsStack, "ADDRESS", string.IsNullOrWhiteSpace(selected.Address) ? "Not provided" : selected.Address, maxW);
        AddDetailField(detailsStack, "NOTES", string.IsNullOrWhiteSpace(selected.Notes) ? "No notes added" : selected.Notes, maxW);

        Label savedFooter = TallyAssets.CreateWrappedLabel(
            "Saved on this device only",
            TallyTheme.SmallFont,
            TallyTheme.InkTertiary,
            maxWidth: maxW,
            padding: new Padding(0, 6, 0, 0));
        savedFooter.Tag = "wrappable";
        detailsStack.Controls.Add(savedFooter);
        detailsCard.Controls.Add(detailsStack);

        // 3. Edit & Delete Actions Bar (Screen 09 + SRS FR04/FR05)
        FlowLayoutPanel actionsBar = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 14, 0, 10)
        };

        PillButton editButton = new()
        {
            Text = "✎  Edit Selected",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 15,
            AutoSize = true,
            MinimumSize = new Size(176, 44),
            Margin = new Padding(0, 0, 12, 6)
        };
        editButton.Click += (_, _) => OpenEditContactDialog(selected);

        PillButton deleteButton = new()
        {
            Text = "🗑  Delete Selected",
            Variant = PillButtonVariant.DangerGhost,
            CornerRadius = 15,
            AutoSize = true,
            MinimumSize = new Size(182, 44),
            Margin = new Padding(0, 0, 0, 6)
        };
        deleteButton.Click += (_, _) => OpenDeleteConfirmationDialog(selected);

        actionsBar.Controls.Add(editButton);
        actionsBar.Controls.Add(deleteButton);

        // Dock.Top reverse order
        _detailContentPanel.Controls.Add(actionsBar);
        _detailContentPanel.Controls.Add(detailsCard);
        _detailContentPanel.Controls.Add(CreateTopSpacer(14));
        _detailContentPanel.Controls.Add(heroCard);

        _detailContentPanel.ResumeLayout();
    }

    private static void AddDetailField(FlowLayoutPanel stack, string labelText, string valueText, int maxW)
    {
        Label caption = TallyAssets.CreateWrappedLabel(
            labelText,
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            maxWidth: maxW,
            padding: new Padding(0, 0, 0, 3));
        caption.Tag = "wrappable";

        bool isPlaceholder = valueText is "Not provided" or "No notes added";
        Label value = TallyAssets.CreateWrappedLabel(
            valueText,
            TallyTheme.BodyFont,
            isPlaceholder ? TallyTheme.InkTertiary : TallyTheme.InkPrimary,
            maxWidth: maxW,
            padding: new Padding(0, 0, 0, 10));
        value.Tag = "wrappable";

        stack.Controls.Add(caption);
        stack.Controls.Add(value);
    }

    private void BuildSettingsView()
    {
        _settingsViewPanel.Dock = DockStyle.Fill;
        _settingsViewPanel.BackColor = TallyTheme.Canvas;
        _settingsViewPanel.Padding = new Padding(36, 28, 36, 28);
        _settingsViewPanel.AutoScroll = true;

        FlowLayoutPanel headerStack = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Padding = new Padding(0, 0, 0, 18)
        };

        Label eyebrow = TallyAssets.CreateWrappedLabel(
            "REPOSITORY SETTINGS",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 0, 0, 4));

        Label title = TallyAssets.CreateWrappedLabel(
            "Your local vault.",
            TallyTheme.HeroTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 4));

        headerStack.Controls.Add(eyebrow);
        headerStack.Controls.Add(title);

        // Static profile preview. The sign-out control is intentionally visual only.
        RoundedPanel profileCard = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 20,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(24)
        };

        FlowLayoutPanel profileStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label profileEyebrow = TallyAssets.CreateWrappedLabel(
            "PROFILE PREVIEW",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 0, 0, 8));

        FlowLayoutPanel profileRow = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };

        FlowLayoutPanel profileIdentity = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 24, 8)
        };

        Label profileName = TallyAssets.CreateWrappedLabel(
            "Chianugo Onyia",
            TallyTheme.SectionTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 4));

        Label profileEmail = TallyAssets.CreateWrappedLabel(
            "chianugoonyia@gmail.com",
            TallyTheme.BodyFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0));

        PillButton signOutButton = new()
        {
            Text = "Sign out",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(116, 42),
            Margin = new Padding(0, 0, 0, 8)
        };

        Label profileNote = TallyAssets.CreateWrappedLabel(
            "Demo profile · account actions are for display only.",
            TallyTheme.SmallFont,
            TallyTheme.InkTertiary,
            padding: new Padding(0));

        profileIdentity.Controls.Add(profileName);
        profileIdentity.Controls.Add(profileEmail);
        profileRow.Controls.Add(profileIdentity);
        profileRow.Controls.Add(signOutButton);
        profileStack.Controls.Add(profileEyebrow);
        profileStack.Controls.Add(profileRow);
        profileStack.Controls.Add(profileNote);
        profileCard.Controls.Add(profileStack);

        // Storage Card
        RoundedPanel storageCard = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 20,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(24)
        };

        FlowLayoutPanel storageStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label storageTitle = TallyAssets.CreateWrappedLabel(
            "Local JSON persistence",
            TallyTheme.SectionTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 6));

        _settingsStorageStatusLabel.Font = TallyTheme.SmallBoldFont;
        _settingsStorageStatusLabel.ForeColor = TallyTheme.InkSecondary;
        _settingsStorageStatusLabel.AutoSize = true;
        _settingsStorageStatusLabel.UseMnemonic = false;
        _settingsStorageStatusLabel.Padding = new Padding(0, 0, 0, 4);

        _settingsStoragePathLabel.Font = TallyTheme.SmallFont;
        _settingsStoragePathLabel.ForeColor = TallyTheme.InkSecondary;
        _settingsStoragePathLabel.AutoSize = true;
        _settingsStoragePathLabel.UseMnemonic = false;
        _settingsStoragePathLabel.Padding = new Padding(0, 0, 0, 16);

        FlowLayoutPanel storageButtons = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent
        };

        PillButton openFolderBtn = new()
        {
            Text = "Open Data Folder",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(168, 42),
            Margin = new Padding(0, 0, 12, 4)
        };
        openFolderBtn.Click += (_, _) => OpenStorageFolderInExplorer();

        PillButton reloadBtn = new()
        {
            Text = "Reload from Disk",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(160, 42),
            Margin = new Padding(0, 0, 0, 4)
        };
        reloadBtn.Click += (_, _) =>
        {
            _manager.Reload();
            RefreshAllData();
            ShowToast("Reloaded contacts from JSON file");
        };

        storageButtons.Controls.Add(openFolderBtn);
        storageButtons.Controls.Add(reloadBtn);

        storageStack.Controls.Add(storageTitle);
        storageStack.Controls.Add(_settingsStorageStatusLabel);
        storageStack.Controls.Add(_settingsStoragePathLabel);
        storageStack.Controls.Add(storageButtons);
        storageCard.Controls.Add(storageStack);

        // Starter / Demo Tools Card
        RoundedPanel starterCard = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 20,
            FillColor = TallyTheme.Lavender,
            BorderThickness = 0f,
            Padding = new Padding(24)
        };

        FlowLayoutPanel starterStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label starterTitle = TallyAssets.CreateWrappedLabel(
            "Sample contacts & welcome view",
            TallyTheme.SectionTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 6));

        Label starterBody = TallyAssets.CreateWrappedLabel(
            "Populate sample records for demonstration or testing, or revisit Tally's welcome screen.",
            TallyTheme.BodyFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0, 0, 0, 16));

        FlowLayoutPanel starterButtons = new()
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = true,
            BackColor = Color.Transparent
        };

        PillButton seedSamplesBtn = new()
        {
            Text = "+  Load sample contacts",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(206, 42),
            Margin = new Padding(0, 0, 12, 4)
        };
        seedSamplesBtn.Click += (_, _) =>
        {
            int added = _manager.SeedSampleContacts();
            RefreshAllData();
            SwitchView(AppView.Records);
            ShowToast(added > 0 ? $"Added {added} sample contacts" : "Sample contacts already exist");
        };

        PillButton showWelcomeBtn = new()
        {
            Text = "View Welcome Screen",
            Variant = PillButtonVariant.OutlineWhite,
            CornerRadius = 14,
            AutoSize = true,
            MinimumSize = new Size(184, 42),
            Margin = new Padding(0, 0, 0, 4)
        };
        showWelcomeBtn.Click += (_, _) => SwitchView(AppView.Welcome);

        starterButtons.Controls.Add(seedSamplesBtn);
        starterButtons.Controls.Add(showWelcomeBtn);

        starterStack.Controls.Add(starterTitle);
        starterStack.Controls.Add(starterBody);
        starterStack.Controls.Add(starterButtons);
        starterCard.Controls.Add(starterStack);

        // About Card
        RoundedPanel aboutCard = new()
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            CornerRadius = 20,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            Padding = new Padding(24)
        };

        FlowLayoutPanel aboutStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label aboutTitle = TallyAssets.CreateWrappedLabel(
            "About Tally — SEN201 Group 13",
            TallyTheme.SectionTitleFont,
            TallyTheme.InkPrimary,
            padding: new Padding(0, 0, 0, 8));

        Label aboutBody = TallyAssets.CreateWrappedLabel(
            "Digital Contact Book built completely in C# (.NET 8 Windows Forms) with layered architecture (Models, DataAccess, BusinessLogic, Forms).\nTeam: Harmonie · Victor · Chianugo. No account, no cloud — your contacts stay on your Windows profile.",
            TallyTheme.BodyFont,
            TallyTheme.InkSecondary,
            padding: new Padding(0));

        aboutStack.Controls.Add(aboutTitle);
        aboutStack.Controls.Add(aboutBody);
        aboutCard.Controls.Add(aboutStack);

        _settingsViewPanel.Resize += (_, _) =>
        {
            int maxW = Math.Max(320, _settingsViewPanel.ClientSize.Width - 130);
            _settingsStorageStatusLabel.MaximumSize = new Size(maxW, 0);
            _settingsStoragePathLabel.MaximumSize = new Size(maxW, 0);
            profileNote.MaximumSize = new Size(maxW, 0);
            starterBody.MaximumSize = new Size(maxW, 0);
            aboutBody.MaximumSize = new Size(maxW, 0);
        };

        _settingsViewPanel.Controls.Add(aboutCard);
        _settingsViewPanel.Controls.Add(CreateTopSpacer(16));
        _settingsViewPanel.Controls.Add(starterCard);
        _settingsViewPanel.Controls.Add(CreateTopSpacer(16));
        _settingsViewPanel.Controls.Add(storageCard);
        _settingsViewPanel.Controls.Add(CreateTopSpacer(16));
        _settingsViewPanel.Controls.Add(profileCard);
        _settingsViewPanel.Controls.Add(headerStack);
    }

    private void RefreshSettingsView()
    {
        bool exists = _manager.HasExistingStorageFile;
        _settingsStorageStatusLabel.Text = exists
            ? $"Status: Active JSON store ({_manager.Count} record{(_manager.Count == 1 ? "" : "s")})"
            : "Status: Not created yet (will be saved automatically on your first add)";
        _settingsStoragePathLabel.Text = $"Path: {_manager.StorageFilePath}";
    }

    private static Panel CreateTopSpacer(int height) => new()
    {
        Dock = DockStyle.Top,
        Height = height,
        BackColor = Color.Transparent
    };

    private static void ClearAndDisposeControls(Control container)
    {
        foreach (Control child in container.Controls.Cast<Control>().ToArray())
        {
            container.Controls.Remove(child);
            child.Dispose();
        }
    }
}
