using System.Text.Json;
using DigitalContactBook.Models;

namespace DigitalContactBook.DataAccess;

/// <summary>
/// Handles local JSON persistence for contact records under LocalApplicationData\DigitalContactBook\contacts.json.
/// </summary>
public class ContactRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public string DataFilePath { get; }

    public ContactRepository(string? customFilePath = null)
    {
        if (!string.IsNullOrWhiteSpace(customFilePath))
        {
            DataFilePath = customFilePath;
        }
        else
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            DataFilePath = Path.Combine(localAppData, "DigitalContactBook", "contacts.json");
        }
    }

    public bool DataFileExists() => File.Exists(DataFilePath);

    /// <summary>
    /// Loads saved contacts from the local JSON file. Returns an empty list if the file does not exist yet.
    /// </summary>
    public List<Contact> LoadContacts()
    {
        if (!File.Exists(DataFilePath))
        {
            return new List<Contact>();
        }

        string json = File.ReadAllText(DataFilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<Contact>();
        }

        List<Contact>? loaded = JsonSerializer.Deserialize<List<Contact>>(json, JsonOptions);
        if (loaded is null)
        {
            return new List<Contact>();
        }

        foreach (Contact contact in loaded)
        {
            if (contact.Id == Guid.Empty)
            {
                contact.Id = Guid.NewGuid();
            }

<<<<<<< HEAD
            contact.FullName = (contact.FullName ?? string.Empty).Trim();
=======
            contact.FirstName = (contact.FirstName ?? string.Empty).Trim();
            contact.LastName = (contact.LastName ?? string.Empty).Trim();
            contact.Gender = (contact.Gender ?? string.Empty).Trim();
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
            contact.PhoneNumber = (contact.PhoneNumber ?? string.Empty).Trim();
            contact.Email = (contact.Email ?? string.Empty).Trim();
            contact.Address = (contact.Address ?? string.Empty).Trim();
            contact.Notes = (contact.Notes ?? string.Empty).Trim();
        }

        return loaded;
    }

    /// <summary>
    /// Persists the provided contacts to the local JSON file using a safe temporary-file replacement strategy.
    /// </summary>
    public void SaveContacts(IEnumerable<Contact> contacts)
    {
        string? directory = Path.GetDirectoryName(DataFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        List<Contact> snapshot = contacts.Select(c => c.Clone()).ToList();
        string json = JsonSerializer.Serialize(snapshot, JsonOptions);

        string tempFilePath = $"{DataFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(tempFilePath, json);
            if (File.Exists(DataFilePath))
            {
                File.Replace(tempFilePath, DataFilePath, destinationBackupFileName: null);
            }
            else
            {
                File.Move(tempFilePath, DataFilePath);
            }
        }
        finally
        {
            if (File.Exists(tempFilePath))
            {
                try
                {
                    File.Delete(tempFilePath);
                }
                catch
                {
                    // Ignore cleanup failures for temporary files.
                }
            }
        }
    }
}
