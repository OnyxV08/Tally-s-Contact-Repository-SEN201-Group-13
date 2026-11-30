using System.Text.Json.Serialization;

namespace DigitalContactBook.Models;

/// <summary>
/// Represents a single personal contact record in Tally's contact repository.
/// </summary>
public class Contact
{
    public Guid Id { get; set; } = Guid.NewGuid();

<<<<<<< HEAD
    public string FullName { get; set; } = string.Empty;
=======
    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Gender { get; set; } = string.Empty;

    // Keeps compatibility with contact JSON files created before separate name fields existed.
    public string FullName
    {
        get => string.Join(" ", new[] { FirstName, LastName }.Where(part => !string.IsNullOrWhiteSpace(part))).Trim();
        set
        {
            string[] parts = (value ?? string.Empty).Trim().Split(' ', 2, StringSplitOptions.RemoveEmptyEntries);
            FirstName = parts.Length > 0 ? parts[0] : string.Empty;
            LastName = parts.Length > 1 ? parts[1] : string.Empty;
        }
    }
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)

    public string PhoneNumber { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;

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
<<<<<<< HEAD
        FullName = FullName,
=======
        FirstName = FirstName,
        LastName = LastName,
        Gender = Gender,
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
        PhoneNumber = PhoneNumber,
        Email = Email,
        Address = Address,
        Notes = Notes,
        CreatedAt = CreatedAt,
        UpdatedAt = UpdatedAt
    };
}
