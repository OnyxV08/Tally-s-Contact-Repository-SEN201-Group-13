namespace DigitalContactBook.Controls;

/// <summary>
/// A panel that paints its background and child updates in one buffered pass.
/// </summary>
public sealed class BufferedPanel : Panel
{
    public BufferedPanel()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.UserPaint,
            true);
        UpdateStyles();
    }
}
