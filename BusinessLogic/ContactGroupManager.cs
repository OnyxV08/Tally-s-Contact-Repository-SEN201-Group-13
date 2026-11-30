using DigitalContactBook.DataAccess;
using DigitalContactBook.Models;

namespace DigitalContactBook.BusinessLogic;

/// <summary>
/// Validates and manages named collections of contacts.
/// </summary>
public class ContactGroupManager
{
    private readonly ContactGroupRepository _repository;
    private readonly ContactManager _contactManager;
    private readonly List<ContactGroup> _groups;

    public ContactGroupManager(ContactManager contactManager, ContactGroupRepository? repository = null)
    {
        _contactManager = contactManager ?? throw new ArgumentNullException(nameof(contactManager));
        _repository = repository ?? new ContactGroupRepository();
        _groups = _repository.LoadGroups();
    }

    public IReadOnlyList<ContactGroup> GetAllGroups() => _groups
        .OrderBy(group => group.Name, StringComparer.OrdinalIgnoreCase)
        .Select(group => group.Clone())
        .ToList();

    public ContactGroup? GetGroupById(Guid id) => _groups.FirstOrDefault(group => group.Id == id)?.Clone();

    public IReadOnlyList<Contact> GetGroupContacts(Guid groupId)
    {
        ContactGroup? group = _groups.FirstOrDefault(candidate => candidate.Id == groupId);
        if (group is null)
        {
            return Array.Empty<Contact>();
        }

        HashSet<Guid> contactIds = group.ContactIds.ToHashSet();
        return _contactManager.GetAllContacts().Where(contact => contactIds.Contains(contact.Id)).ToList();
    }

    public bool SaveGroup(ContactGroup editedGroup, out string errorMessage)
    {
        ArgumentNullException.ThrowIfNull(editedGroup);
        errorMessage = string.Empty;

        string name = (editedGroup.Name ?? string.Empty).Trim();
        if (name.Length == 0)
        {
            errorMessage = "Enter a name for this group.";
            return false;
        }

        if (_groups.Any(group => group.Id != editedGroup.Id && string.Equals(group.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            errorMessage = "A group with this name already exists.";
            return false;
        }

        int existingIndex = _groups.FindIndex(group => group.Id == editedGroup.Id);
        if (editedGroup.Id != Guid.Empty && existingIndex < 0)
        {
            errorMessage = "This group could not be found.";
            return false;
        }

        ContactGroup? existing = existingIndex >= 0 ? _groups[existingIndex] : null;
        DateTime now = DateTime.UtcNow;
        HashSet<Guid> validContactIds = _contactManager.GetAllContacts().Select(contact => contact.Id).ToHashSet();
        ContactGroup normalized = new()
        {
            Id = existing?.Id ?? (editedGroup.Id == Guid.Empty ? Guid.NewGuid() : editedGroup.Id),
            Name = name,
            ContactIds = editedGroup.ContactIds
                .Distinct()
                .Where(validContactIds.Contains)
                .ToList(),
            CreatedAt = existing?.CreatedAt ?? now,
            UpdatedAt = now
        };

        editedGroup.Id = normalized.Id;
        editedGroup.Name = normalized.Name;
        editedGroup.ContactIds = normalized.ContactIds.ToList();

        if (existingIndex >= 0)
        {
            _groups[existingIndex] = normalized;
        }
        else
        {
            _groups.Add(normalized);
        }

        _repository.SaveGroups(_groups);
        return true;
    }

    public bool DeleteGroup(Guid id)
    {
        int removed = _groups.RemoveAll(group => group.Id == id);
        if (removed == 0)
        {
            return false;
        }

        _repository.SaveGroups(_groups);
        return true;
    }

    public void RemoveContactFromAllGroups(Guid contactId)
    {
        bool changed = false;
        foreach (ContactGroup group in _groups)
        {
            changed |= group.ContactIds.RemoveAll(id => id == contactId) > 0;
        }

        if (changed)
        {
            _repository.SaveGroups(_groups);
        }
    }
}
