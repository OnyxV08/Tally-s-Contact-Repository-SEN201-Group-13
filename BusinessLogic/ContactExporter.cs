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
<<<<<<< HEAD
    ///   Name,Phone Number,Email
=======
    ///   First Name,Last Name,Gender,Phone Number,Email
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
    /// Each field is wrapped in double-quotes; embedded quotes are doubled.
    /// </summary>
    public static void ExportToCsv(IEnumerable<Contact> contacts, string filePath)
    {
        using StreamWriter writer = new(filePath, append: false, encoding: new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
<<<<<<< HEAD
        writer.WriteLine("Name,Phone Number,Email");
        foreach (Contact c in contacts)
        {
            writer.WriteLine(
                $"{QuoteCsv(c.FullName)},{QuoteCsv(c.PhoneNumber)},{QuoteCsv(c.Email)}");
=======
        writer.WriteLine("First Name,Last Name,Gender,Phone Number,Email");
        foreach (Contact c in contacts)
        {
            writer.WriteLine(
                $"{QuoteCsv(c.FirstName)},{QuoteCsv(c.LastName)},{QuoteCsv(c.Gender)},{QuoteCsv(c.PhoneNumber)},{QuoteCsv(c.Email)}");
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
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

<<<<<<< HEAD
            writer.WriteLine($"Name:  {c.FullName}");
=======
            writer.WriteLine($"First name: {c.FirstName}");
            writer.WriteLine($"Last name:  {c.LastName}");
            writer.WriteLine($"Gender:     {(string.IsNullOrWhiteSpace(c.Gender) ? "(not specified)" : c.Gender)}");
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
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
