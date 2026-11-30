using System.Text.Json;
using DigitalContactBook.Models;

namespace DigitalContactBook.DataAccess;

/// <summary>
/// Stores contact groups in a local JSON file alongside the contact repository.
/// </summary>
public class ContactGroupRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public string DataFilePath { get; }

    public ContactGroupRepository(string? customFilePath = null)
    {
        if (!string.IsNullOrWhiteSpace(customFilePath))
        {
            DataFilePath = customFilePath;
        }
        else
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            DataFilePath = Path.Combine(localAppData, "DigitalContactBook", "groups.json");
        }
    }

    public List<ContactGroup> LoadGroups()
    {
        if (!File.Exists(DataFilePath))
        {
            return new List<ContactGroup>();
        }

        string json = File.ReadAllText(DataFilePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            return new List<ContactGroup>();
        }

        List<ContactGroup>? loaded = JsonSerializer.Deserialize<List<ContactGroup>>(json, JsonOptions);
        if (loaded is null)
        {
            return new List<ContactGroup>();
        }

        foreach (ContactGroup group in loaded)
        {
            if (group.Id == Guid.Empty)
            {
                group.Id = Guid.NewGuid();
            }

            group.Name = (group.Name ?? string.Empty).Trim();
            group.ContactIds ??= new List<Guid>();
            group.ContactIds = group.ContactIds.Where(id => id != Guid.Empty).Distinct().ToList();
        }

        return loaded;
    }

    public void SaveGroups(IEnumerable<ContactGroup> groups)
    {
        string? directory = Path.GetDirectoryName(DataFilePath);
        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        string json = JsonSerializer.Serialize(groups.Select(group => group.Clone()).ToList(), JsonOptions);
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
