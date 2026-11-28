using DigitalContactBook.BusinessLogic;
using DigitalContactBook.DataAccess;
using DigitalContactBook.Forms;

namespace DigitalContactBook;

internal static class Program
{
    /// <summary>
    /// The main entry point for Tally's Digital Contact Book desktop application.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        ContactRepository repository = new();
        ContactManager manager = new(repository);

        Application.Run(new MainForm(manager));
    }
}
