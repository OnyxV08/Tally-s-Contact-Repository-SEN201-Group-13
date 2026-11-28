using DigitalContactBook.Controls;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Forms;

/// <summary>
/// Confirmation dialog before permanently deleting a contact record, matching Tally's "Before you let go." screen.
/// </summary>
public class DeleteConfirmationForm : Form
{
    private readonly Contact _contact;

    public DeleteConfirmationForm(Contact contact)
    {
        _contact = contact ?? throw new ArgumentNullException(nameof(contact));
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        Text = "Delete Record — Tally";
        Icon = TallyAssets.AppIcon;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(480, 480);
        BackColor = TallyTheme.Canvas;
        Font = TallyTheme.BodyFont;

        const int contentWidth = 424;

        FlowLayoutPanel root = new()
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(28, 24, 28, 24),
            BackColor = TallyTheme.Canvas
        };
        Controls.Add(root);

        Label eyebrow = TallyAssets.CreateWrappedLabel(
            "DELETE RECORD",
            TallyTheme.EyebrowFont,
            TallyTheme.InkSecondary,
            maxWidth: contentWidth,
            padding: new Padding(0, 0, 0, 4));

        Label title = TallyAssets.CreateWrappedLabel(
            "Before you let go.",
            TallyTheme.PageTitleFont,
            TallyTheme.InkPrimary,
            maxWidth: contentWidth,
            padding: new Padding(0, 0, 0, 14));

        RoundedPanel warningCard = new()
        {
            CornerRadius = 18,
            FillColor = TallyTheme.Lavender,
            BorderThickness = 0f,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = contentWidth,
            Padding = new Padding(20, 16, 20, 18),
            Margin = new Padding(0, 0, 0, 12)
        };

        FlowLayoutPanel warningStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label iconLabel = new()
        {
            Text = "🗑",
            Font = new Font("Segoe UI Emoji", 13f),
            ForeColor = TallyTheme.InkPrimary,
            AutoSize = true,
            Padding = new Padding(0, 0, 0, 6)
        };

        Label promptTitle = TallyAssets.CreateWrappedLabel(
            $"Delete {_contact.FullName}?",
            TallyTheme.SectionTitleFont,
            TallyTheme.InkPrimary,
            maxWidth: contentWidth - 44,
            padding: new Padding(0, 0, 0, 6));

        Label promptBody = TallyAssets.CreateWrappedLabel(
            "This permanently removes this record from your device. This cannot be undone.",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: contentWidth - 44,
            padding: new Padding(0));

        warningStack.Controls.Add(iconLabel);
        warningStack.Controls.Add(promptTitle);
        warningStack.Controls.Add(promptBody);
        warningCard.Controls.Add(warningStack);

        RoundedPanel previewCard = new()
        {
            CornerRadius = 16,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = 1f,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Width = contentWidth,
            Padding = new Padding(18, 12, 18, 12),
            Margin = new Padding(0, 0, 0, 12)
        };

        FlowLayoutPanel previewStack = new()
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Color.Transparent
        };

        Label previewName = TallyAssets.CreateWrappedLabel(
            _contact.FullName,
            TallyTheme.BodyBoldFont,
            TallyTheme.InkPrimary,
            maxWidth: contentWidth - 40,
            padding: new Padding(0, 0, 0, 2));

        Label previewPhone = TallyAssets.CreateWrappedLabel(
            _contact.PhoneNumber,
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: contentWidth - 40,
            padding: new Padding(0));

        previewStack.Controls.Add(previewName);
        previewStack.Controls.Add(previewPhone);
        previewCard.Controls.Add(previewStack);

        Label noteLabel = TallyAssets.CreateWrappedLabel(
            "Only this record will be deleted. All your other records will stay as they are.",
            TallyTheme.SmallFont,
            TallyTheme.InkSecondary,
            maxWidth: contentWidth,
            padding: new Padding(0, 0, 0, 14));

        PillButton keepButton = new()
        {
            Text = "Keep record",
            Variant = PillButtonVariant.PrimaryDark,
            CornerRadius = 16,
            Size = new Size(contentWidth, 44),
            Margin = new Padding(0, 0, 0, 8),
            DialogResult = DialogResult.Cancel
        };

        PillButton deleteButton = new()
        {
            Text = "🗑  Yes, delete permanently",
            Variant = PillButtonVariant.SecondaryLavender,
            CornerRadius = 16,
            Size = new Size(contentWidth, 44),
            DialogResult = DialogResult.Yes
        };

        root.Controls.Add(eyebrow);
        root.Controls.Add(title);
        root.Controls.Add(warningCard);
        root.Controls.Add(previewCard);
        root.Controls.Add(noteLabel);
        root.Controls.Add(keepButton);
        root.Controls.Add(deleteButton);

        AcceptButton = keepButton;
        CancelButton = keepButton;

        Shown += (_, _) =>
        {
            int desiredHeight = root.PreferredSize.Height + 12;
            if (desiredHeight > ClientSize.Height)
            {
                ClientSize = new Size(ClientSize.Width, desiredHeight);
            }
        };
    }
}
