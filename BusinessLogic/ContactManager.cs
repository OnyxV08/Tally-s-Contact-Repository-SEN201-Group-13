using System.Net.Mail;
using System.Text.RegularExpressions;
using DigitalContactBook.DataAccess;
using DigitalContactBook.Models;

namespace DigitalContactBook.BusinessLogic;

public readonly record struct ContactValidationResult(bool IsValid, string ErrorMessage, string? FieldName = null)
{
    public static ContactValidationResult Success() => new(true, string.Empty, null);
    public static ContactValidationResult Failure(string message, string? fieldName = null) => new(false, message, fieldName);
}

/// <summary>
/// Manages contact operations, input validation, duplicate-phone checks, and search queries.
/// </summary>
public partial class ContactManager
{
    private readonly ContactRepository _repository;
    private readonly List<Contact> _contacts;

    public string StorageFilePath => _repository.DataFilePath;

    public bool HasExistingStorageFile => _repository.DataFileExists();

    public ContactManager(ContactRepository? repository = null)
    {
        _repository = repository ?? new ContactRepository();
        _contacts = _repository.LoadContacts();
    }

    public int Count => _contacts.Count;

    public IReadOnlyList<Contact> GetAllContacts()
    {
        return _contacts
            .OrderBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.PhoneNumber, StringComparer.OrdinalIgnoreCase)
            .Select(c => c.Clone())
            .ToList();
    }

    public IReadOnlyList<Contact> GetFavoriteContacts(string? query = null)
    {
        IEnumerable<Contact> favorites = _contacts.Where(c => c.IsFavorite);
        if (!string.IsNullOrWhiteSpace(query))
        {
            string trimmed = query.Trim();
            string normalizedDigits = ExtractDigits(trimmed);
            favorites = favorites.Where(c =>
                c.FullName.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                c.PhoneNumber.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(normalizedDigits) && ExtractDigits(c.PhoneNumber).Contains(normalizedDigits, StringComparison.Ordinal)));
        }

        return favorites
            .OrderBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.PhoneNumber, StringComparer.OrdinalIgnoreCase)
            .Select(c => c.Clone())
            .ToList();
    }

    public bool ToggleFavorite(Guid id)
    {
        Contact? contact = _contacts.FirstOrDefault(c => c.Id == id);
        if (contact is null)
        {
            return false;
        }

        contact.IsFavorite = !contact.IsFavorite;
        contact.UpdatedAt = DateTime.UtcNow;
        _repository.SaveContacts(_contacts);
        return contact.IsFavorite;
    }

    public IReadOnlyList<Contact> GetRecentlyAddedContacts(int limit = 5)
    {
        return _contacts
            .OrderByDescending(c => c.CreatedAt)
            .ThenBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
            .Take(Math.Max(0, limit))
            .Select(c => c.Clone())
            .ToList();
    }

    public Contact? GetContactById(Guid id)
    {
        return _contacts.FirstOrDefault(c => c.Id == id)?.Clone();
    }

    /// <summary>
    /// Returns the 1-based sorted index of a contact for display badges (e.g. NO. 025).
    /// </summary>
    public int GetDisplayOrderNumber(Guid id)
    {
        List<Contact> ordered = _contacts
            .OrderBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.PhoneNumber, StringComparer.OrdinalIgnoreCase)
            .ToList();

        int index = ordered.FindIndex(c => c.Id == id);
        return index >= 0 ? index + 1 : 0;
    }

    public IReadOnlyList<Contact> SearchContacts(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return GetAllContacts();
        }

        string trimmed = query.Trim();
        string normalizedDigits = ExtractDigits(trimmed);

        return _contacts
            .Where(c =>
                c.FullName.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                c.PhoneNumber.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(trimmed, StringComparison.OrdinalIgnoreCase) ||
                (!string.IsNullOrEmpty(normalizedDigits) && ExtractDigits(c.PhoneNumber).Contains(normalizedDigits, StringComparison.Ordinal)))
            .OrderBy(c => c.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(c => c.PhoneNumber, StringComparer.OrdinalIgnoreCase)
            .Select(c => c.Clone())
            .ToList();
    }

    public ContactValidationResult ValidateContact(Contact contact, Guid? excludingContactId = null)
    {
        ArgumentNullException.ThrowIfNull(contact);

        string firstName = (contact.FirstName ?? string.Empty).Trim();
        string lastName = (contact.LastName ?? string.Empty).Trim();
        string phoneNumber = (contact.PhoneNumber ?? string.Empty).Trim();
        string email = (contact.Email ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(firstName) && string.IsNullOrWhiteSpace(lastName))
        {
            return ContactValidationResult.Failure("First and last names are required.", nameof(Contact.FullName));
        }

        if (string.IsNullOrWhiteSpace(firstName))
        {
            return ContactValidationResult.Failure("First name is required.", nameof(Contact.FirstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            return ContactValidationResult.Failure("Last name is required.", nameof(Contact.LastName));
        }

        if (string.IsNullOrWhiteSpace(phoneNumber))
        {
            return ContactValidationResult.Failure("Phone number is required.", nameof(Contact.PhoneNumber));
        }

        if (!AllowedPhoneCharactersRegex().IsMatch(phoneNumber))
        {
            return ContactValidationResult.Failure("Phone number contains invalid characters. Use digits, spaces, +, -, or parentheses.", nameof(Contact.PhoneNumber));
        }

        string digits = ExtractDigits(phoneNumber);
        if (digits.Length < 7 || digits.Length > 15)
        {
            return ContactValidationResult.Failure("Phone number must contain between 7 and 15 digits.", nameof(Contact.PhoneNumber));
        }

        if (IsDuplicatePhoneNumber(digits, excludingContactId))
        {
            return ContactValidationResult.Failure("This phone number is already assigned to another contact.", nameof(Contact.PhoneNumber));
        }

        if (!string.IsNullOrWhiteSpace(email) && !IsValidEmail(email))
        {
            return ContactValidationResult.Failure("Please enter a valid email address (for example, name@example.com).", nameof(Contact.Email));
        }

        return ContactValidationResult.Success();
    }

    public ContactValidationResult AddContact(Contact contact, out Contact? createdContact)
    {
        createdContact = null;
        ContactValidationResult validation = ValidateContact(contact);
        if (!validation.IsValid)
        {
            return validation;
        }

        DateTime now = DateTime.UtcNow;
        Contact newRecord = NormalizeContact(contact);
        newRecord.Id = contact.Id == Guid.Empty ? Guid.NewGuid() : contact.Id;
        newRecord.CreatedAt = now;
        newRecord.UpdatedAt = now;

        _contacts.Add(newRecord);
        _repository.SaveContacts(_contacts);

        createdContact = newRecord.Clone();
        return ContactValidationResult.Success();
    }

    public ContactValidationResult UpdateContact(Contact updatedContact)
    {
        ArgumentNullException.ThrowIfNull(updatedContact);

        int existingIndex = _contacts.FindIndex(c => c.Id == updatedContact.Id);
        if (existingIndex < 0)
        {
            return ContactValidationResult.Failure("The selected contact could not be found.");
        }

        ContactValidationResult validation = ValidateContact(updatedContact, updatedContact.Id);
        if (!validation.IsValid)
        {
            return validation;
        }

        Contact existing = _contacts[existingIndex];
        Contact normalized = NormalizeContact(updatedContact);
        normalized.Id = existing.Id;
        normalized.CreatedAt = existing.CreatedAt;
        normalized.IsFavorite = existing.IsFavorite;
        normalized.UpdatedAt = DateTime.UtcNow;

        _contacts[existingIndex] = normalized;
        _repository.SaveContacts(_contacts);

        return ContactValidationResult.Success();
    }

    public bool DeleteContact(Guid id)
    {
        int removed = _contacts.RemoveAll(c => c.Id == id);
        if (removed == 0)
        {
            return false;
        }

        _repository.SaveContacts(_contacts);
        return true;
    }

    public void Reload()
    {
        _contacts.Clear();
        _contacts.AddRange(_repository.LoadContacts());
    }

    /// <summary>
    /// Seeds realistic sample contacts (inspired by Tally's design preview) if they do not conflict with existing phone numbers.
    /// Returns the number of records added.
    /// </summary>
    public int SeedSampleContacts()
    {
        Contact[] samples =
        {
            new()
            {
                FirstName = "Amara",
                LastName = "Okafor",
                PhoneNumber = "+234 803 456 7890",
                Email = "amara.okafor@example.com",
                Address = "12 Fola Osibo Street, Lekki, Lagos",
                Notes = "Met at the Lagos design meetup. Follow up on Friday."
            },
            new()
            {
                FirstName = "Ava",
                LastName = "Thompson",
                PhoneNumber = "+1 202 555 0148",
                Email = "ava.thompson@example.com",
                Address = "742 Evergreen Terrace, Washington, DC",
                Notes = "Product research partner."
            },
            new()
            {
                FirstName = "Ben",
                LastName = "Carter",
                PhoneNumber = "+1 415 555 0123",
                Email = "ben.carter@example.com",
                Address = "410 Townsend St, San Francisco, CA",
                Notes = "Available mornings PST."
            },
            new()
            {
                FirstName = "Bola",
                LastName = "Adeyemi",
                PhoneNumber = "+234 805 123 4567",
                Email = "bola.adeyemi@example.com",
                Address = "48 Awolowo Road, Ikoyi, Lagos",
                Notes = "Architecture review contact."
            },
            new()
            {
                FirstName = "Chiamaka",
                LastName = "Eze",
                PhoneNumber = "+234 809 345 6789",
                Email = "chiamaka.eze@example.com",
                Address = "19 Ademola Adetokunbo Crescent, Abuja",
                Notes = "Software engineering study group."
            },
            new()
            {
                FirstName = "Daniel",
                LastName = "Cole",
                PhoneNumber = "+44 7700 900123",
                Email = "daniel.cole@example.com",
                Address = "22 Baker Street, London, UK",
                Notes = "Always reliable for typography feedback."
            },
            new()
            {
                FirstName = "Zuri",
                LastName = "Adeyemi",
                PhoneNumber = "+234 812 345 6780",
                Email = "zuri.adeyemi@example.com",
                Address = "Wuse 2, Abuja, Nigeria",
                Notes = "Met at the community design workshop."
            }
        };

        int added = 0;
        DateTime baseTime = DateTime.UtcNow.AddMinutes(-samples.Length);
        for (int i = 0; i < samples.Length; i++)
        {
            Contact sample = samples[i];
            if (ValidateContact(sample).IsValid)
            {
                sample.CreatedAt = baseTime.AddMinutes(i);
                sample.UpdatedAt = sample.CreatedAt;
                _contacts.Add(sample);
                added++;
            }
        }

        if (added > 0)
        {
            _repository.SaveContacts(_contacts);
        }

        return added;
    }

    private bool IsDuplicatePhoneNumber(string candidateDigits, Guid? excludingContactId)
    {
        return _contacts.Any(c =>
            (!excludingContactId.HasValue || c.Id != excludingContactId.Value) &&
            string.Equals(ExtractDigits(c.PhoneNumber), candidateDigits, StringComparison.Ordinal));
    }

    private static Contact NormalizeContact(Contact source) => new()
    {
        Id = source.Id,
        FirstName = (source.FirstName ?? string.Empty).Trim(),
        LastName = (source.LastName ?? string.Empty).Trim(),
        Gender = (source.Gender ?? string.Empty).Trim(),
        PhoneNumber = (source.PhoneNumber ?? string.Empty).Trim(),
        Email = (source.Email ?? string.Empty).Trim(),
        Address = (source.Address ?? string.Empty).Trim(),
        Notes = (source.Notes ?? string.Empty).Trim(),
        IsFavorite = source.IsFavorite,
        CreatedAt = source.CreatedAt,
        UpdatedAt = source.UpdatedAt
    };

    public static string ExtractDigits(string? input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        Span<char> buffer = stackalloc char[input.Length];
        int count = 0;
        foreach (char ch in input)
        {
            if (char.IsDigit(ch))
            {
                buffer[count++] = ch;
            }
        }

        return new string(buffer[..count]);
    }

    private static bool IsValidEmail(string email)
    {
        if (email.Contains(' ') || email.StartsWith('.') || email.EndsWith('.'))
        {
            return false;
        }

        try
        {
            MailAddress address = new(email);
            if (!string.Equals(address.Address, email, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            int atIndex = email.IndexOf('@');
            if (atIndex <= 0 || atIndex >= email.Length - 3)
            {
                return false;
            }

            string domain = email[(atIndex + 1)..];
            int dotIndex = domain.IndexOf('.');
            return dotIndex > 0 && dotIndex < domain.Length - 1 && !domain.Contains("..");
        }
        catch
        {
            return false;
        }
    }

    [GeneratedRegex(@"^[0-9+\-\s()]+$")]
    private static partial Regex AllowedPhoneCharactersRegex();
}
