using System.Text.Json.Serialization;

namespace DigitalContactBook.Models;

/// <summary>
/// Represents a single personal contact record in Tally's contact repository.
/// </summary>
public class Contact
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string FullName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [JsonIgnore]
    public string InitialLetter
    {
        get
        {
            if (string.IsNullOrWhiteSpace(FullName))
            {
                return "#";
            }

            char first = char.ToUpperInvariant(FullName.Trim()[0]);
            return char.IsLetter(first) ? first.ToString() : "#";
        }
    }

    public Contact Clone() => new()
    {
        Id = Id,
        FullName = FullName,
        PhoneNumber = PhoneNumber,
        Email = Email,
        Address = Address,
        Notes = Notes,
        IsFavorite = IsFavorite,
        CreatedAt = CreatedAt,
        UpdatedAt = UpdatedAt
    };
}
