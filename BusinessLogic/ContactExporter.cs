using System.Text;
using DigitalContactBook.Models;

namespace DigitalContactBook.BusinessLogic;

/// <summary>
/// Provides static helpers to export contact data to .csv or .txt files.
/// No external NuGet packages — uses only System.IO.
/// </summary>
public static class ContactExporter
{
    // -----------------------------------------------------------------------
    // CSV export
    // -----------------------------------------------------------------------

    /// <summary>
    /// Writes <paramref name="contacts"/> to a UTF-8 CSV file at
    /// <paramref name="filePath"/> with the header:
    ///   Name,Gender,Phone Number,Email
    /// Each field is wrapped in double-quotes; embedded quotes are doubled.
    /// </summary>
    public static void ExportToCsv(IEnumerable<Contact> contacts, string filePath)
    {
        using StreamWriter writer = new(filePath, append: false, encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        writer.WriteLine("Name,Gender,Phone Number,Email");
        foreach (Contact c in contacts)
        {
            writer.WriteLine(
                $"{QuoteCsv(c.FullName)},{QuoteCsv(c.Gender)},{QuoteCsv(c.PhoneNumber)},{QuoteCsv(c.Email)}");
        }
    }

    // -----------------------------------------------------------------------
    // Plain-text export
    // -----------------------------------------------------------------------

    /// <summary>
    /// Writes <paramref name="contacts"/> to a UTF-8 plain-text file at
    /// <paramref name="filePath"/>. Each contact is formatted as:
    ///   Name: …
    ///   Phone: …
    ///   Email: …
    ///   ---
    /// </summary>
    public static void ExportToTxt(IEnumerable<Contact> contacts, string filePath)
    {
        using StreamWriter writer = new(filePath, append: false, encoding: Encoding.UTF8);
        bool first = true;
        foreach (Contact c in contacts)
        {
            if (!first) writer.WriteLine();
            first = false;

            writer.WriteLine($"Name:  {c.FullName}");
            writer.WriteLine($"Gender: {(string.IsNullOrWhiteSpace(c.Gender) ? "(not provided)" : c.Gender)}");
            writer.WriteLine($"Phone: {c.PhoneNumber}");
            writer.WriteLine($"Email: {(string.IsNullOrWhiteSpace(c.Email) ? "(none)" : c.Email)}");
            writer.WriteLine("---");
        }
    }

    // -----------------------------------------------------------------------
    // Helpers
    // -----------------------------------------------------------------------

    private static string QuoteCsv(string? value)
    {
        value ??= string.Empty;
        // Double any embedded double-quote chars, then wrap in quotes.
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
