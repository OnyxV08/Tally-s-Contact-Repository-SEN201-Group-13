namespace DigitalContactBook.Models;

/// <summary>
/// A named collection of contacts. A contact can belong to more than one group.
/// </summary>
public class ContactGroup
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public List<Guid> ContactIds { get; set; } = new();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ContactGroup Clone() => new()
    {
        Id = Id,
        Name = Name,
        ContactIds = ContactIds.ToList(),
        CreatedAt = CreatedAt,
        UpdatedAt = UpdatedAt
    };
}
