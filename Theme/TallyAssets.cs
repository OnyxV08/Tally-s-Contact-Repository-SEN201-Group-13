using System.Reflection;
using System.Runtime.InteropServices;
using DigitalContactBook.Controls;

namespace DigitalContactBook.Theme;

/// <summary>
/// Loads embedded brand assets (Tally logo) and provides reusable DPI-safe UI helpers.
/// </summary>
public static class TallyAssets
{
    private static readonly Lazy<Image?> CachedLogoImage = new(LoadEmbeddedLogo);
    private static readonly Lazy<Icon?> CachedAppIcon = new(CreateAppIcon);

    public static Image? LogoImage => CachedLogoImage.Value;

    public static Icon? AppIcon => CachedAppIcon.Value;

    /// <summary>
    /// Creates a crisp rounded-square badge containing Tally logo.png.
    /// </summary>
    public static RoundedPanel CreateLogoBadge(int size, int cornerRadius = 16, int innerPadding = 8, bool showBorder = true)
    {
        RoundedPanel badge = new()
        {
            Size = new Size(size, size),
            MinimumSize = new Size(size, size),
            MaximumSize = new Size(size, size),
            CornerRadius = cornerRadius,
            FillColor = TallyTheme.Surface,
            BorderColor = TallyTheme.BorderSubtle,
            BorderThickness = showBorder ? 1f : 0f,
            Padding = new Padding(innerPadding)
        };

        PictureBox picture = new()
        {
            Dock = DockStyle.Fill,
            Image = LogoImage,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.Transparent
        };

        badge.Controls.Add(picture);
        return badge;
    }

    /// <summary>
    /// Creates an auto-sized, non-mnemonic Label that wraps cleanly without clipping text or ampersands.
    /// </summary>
    public static Label CreateWrappedLabel(string text, Font font, Color color, int maxWidth = 0, Padding? padding = null)
    {
        Label label = new()
        {
            Text = text,
            Font = font,
            ForeColor = color,
            AutoSize = true,
            UseMnemonic = false,
            BackColor = Color.Transparent,
            Padding = padding ?? new Padding(0, 0, 0, 3)
        };

        if (maxWidth > 0)
        {
            label.MaximumSize = new Size(maxWidth, 0);
        }

        return label;
    }

    private static Image? LoadEmbeddedLogo()
    {
        Assembly assembly = Assembly.GetExecutingAssembly();
        string? resourceName = assembly
            .GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith("Tally logo.png", StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(resourceName))
        {
            using Stream? stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is not null)
            {
                using Image loaded = Image.FromStream(stream);
                return new Bitmap(loaded);
            }
        }

        string diskPath = Path.Combine(AppContext.BaseDirectory, "Assets", "Tally logo.png");
        if (File.Exists(diskPath))
        {
            using Image loaded = Image.FromFile(diskPath);
            return new Bitmap(loaded);
        }

        return null;
    }

    private static Icon? CreateAppIcon()
    {
        if (LogoImage is not Bitmap source)
        {
            return null;
        }

        try
        {
            using Bitmap resized = new(source, new Size(64, 64));
            IntPtr hIcon = resized.GetHicon();
            try
            {
                using Icon temp = Icon.FromHandle(hIcon);
                return (Icon)temp.Clone();
            }
            finally
            {
                DestroyIcon(hIcon);
            }
        }
        catch
        {
            return null;
        }
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);
}
