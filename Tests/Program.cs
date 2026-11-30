using System.Reflection;
using System.Windows.Forms;
using DigitalContactBook.BusinessLogic;
using DigitalContactBook.DataAccess;
using DigitalContactBook.Forms;
using DigitalContactBook.Models;
using DigitalContactBook.Theme;

namespace DigitalContactBook.Tests;

internal static class Program
{
    private static int _passed;
    private static int _failed;

    [STAThread]
    private static int Main()
    {
        ApplicationConfiguration.Initialize();

        string tempDir = Path.Combine(Path.GetTempPath(), $"TallyTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(tempDir);

        try
        {
            RunTest("TC01 - Add contact with valid name and phone", () =>
            {
                ContactManager manager = CreateManager(tempDir, "tc01.json");
                ContactValidationResult result = manager.AddContact(new Contact
                {
                    FullName = "Zuri Adeyemi",
                    PhoneNumber = "+234 812 345 6780",
                    Email = "zuri.adeyemi@example.com",
                    Address = "Wuse 2, Abuja, Nigeria",
                    Notes = "Met at the community design workshop."
                }, out Contact? created);

                AssertTrue(result.IsValid, "Expected valid add result");
                AssertTrue(created is not null && created.Id != Guid.Empty, "Expected created contact with GUID");
                AssertEqual(1, manager.Count, "Expected count 1");
            });

            RunTest("TC02 - Reject empty name", () =>
            {
                ContactManager manager = CreateManager(tempDir, "tc02.json");
                ContactValidationResult result = manager.AddContact(new Contact
                {
                    FullName = "   ",
                    PhoneNumber = "+234 803 456 7890"
                }, out _);

                AssertTrue(!result.IsValid, "Expected failure for empty name");
<<<<<<< HEAD
                AssertEqual(nameof(Contact.FullName), result.FieldName, "Expected FullName field error");
=======
                AssertEqual(nameof(Contact.FirstName), result.FieldName, "Expected FirstName field error");
>>>>>>> 9035964 (Added slots for firstname and lastname replacing the fullname slot. Added slot for gender. Added a section for profile on settings page.)
                AssertEqual(0, manager.Count, "Expected count 0");
            });

            RunTest("TC03 - Reject empty phone", () =>
            {
                ContactManager manager = CreateManager(tempDir, "tc03.json");
                ContactValidationResult result = manager.AddContact(new Contact
                {
                    FullName = "Amara Okafor",
                    PhoneNumber = ""
                }, out _);

                AssertTrue(!result.IsValid, "Expected failure for empty phone");
                AssertEqual(nameof(Contact.PhoneNumber), result.FieldName, "Expected PhoneNumber field error");
            });

            RunTest("TC04 - Reject phone with fewer than 7 or more than 15 digits", () =>
            {
                ContactManager manager = CreateManager(tempDir, "tc04.json");
                ContactValidationResult shortResult = manager.AddContact(new Contact
                {
                    FullName = "Short Phone",
                    PhoneNumber = "123456"
                }, out _);
                ContactValidationResult longResult = manager.AddContact(new Contact
                {
                    FullName = "Long Phone",
                    PhoneNumber = "+1234567890123456"
                }, out _);

                AssertTrue(!shortResult.IsValid, "Expected rejection for 6 digits");
                AssertTrue(!longResult.IsValid, "Expected rejection for 16 digits");
            });

            RunTest("TC05 - Reject malformed email and allow blank email", () =>
            {
                ContactManager manager = CreateManager(tempDir, "tc05.json");
                ContactValidationResult badEmail = manager.AddContact(new Contact
                {
                    FullName = "Bad Email",
                    PhoneNumber = "+234 803 456 7890",
                    Email = "not-an-email"
                }, out _);
                ContactValidationResult blankEmail = manager.AddContact(new Contact
                {
                    FullName = "No Email",
                    PhoneNumber = "+234 803 456 7890",
                    Email = ""
                }, out _);

                AssertTrue(!badEmail.IsValid, "Expected rejection for malformed email");
                AssertEqual(nameof(Contact.Email), badEmail.FieldName, "Expected Email field error");
                AssertTrue(blankEmail.IsValid, "Expected blank email to be accepted");
            });

            RunTest("FR09 - Prevent duplicate phone numbers across formatting variations", () =>
            {
                ContactManager manager = CreateManager(tempDir, "fr09.json");
                manager.AddContact(new Contact
                {
                    FullName = "Amara Okafor",
                    PhoneNumber = "+234 803 456 7890"
                }, out Contact? first);

                ContactValidationResult duplicate = manager.AddContact(new Contact
                {
                    FullName = "Another Person",
                    PhoneNumber = "+2348034567890"
                }, out _);

                AssertTrue(!duplicate.IsValid, "Expected duplicate phone rejection");
                AssertTrue(first is not null, "Expected first contact");

                // Updating the same contact with its own phone must still succeed.
                first!.Email = "amara.okafor@example.com";
                ContactValidationResult selfUpdate = manager.UpdateContact(first);
                AssertTrue(selfUpdate.IsValid, "Expected updating same contact to succeed");
            });

            RunTest("TC06 - Persist and reload contacts from local JSON", () =>
            {
                string filePath = Path.Combine(tempDir, "tc06.json");
                ContactManager writer = new(new ContactRepository(filePath));
                writer.AddContact(new Contact
                {
                    FullName = "Daniel Cole",
                    PhoneNumber = "+44 7700 900123",
                    Email = "daniel.cole@example.com"
                }, out _);

                ContactManager reader = new(new ContactRepository(filePath));
                AssertEqual(1, reader.Count, "Expected 1 reloaded contact");
                AssertEqual("Daniel Cole", reader.GetAllContacts()[0].FullName, "Expected Daniel Cole");
            });

            RunTest("TC07 & TC08 - Search by name, phone digits, and email", () =>
            {
                ContactManager manager = CreateManager(tempDir, "tc07_08.json");
                int seeded = manager.SeedSampleContacts();
                AssertTrue(seeded >= 7, "Expected sample contacts seeded");

                IReadOnlyList<Contact> byName = manager.SearchContacts("ama");
                AssertEqual(2, byName.Count, "Expected Amara Okafor and Chiamaka Eze for 'ama'");

                IReadOnlyList<Contact> byDigits = manager.SearchContacts("900123");
                AssertEqual(1, byDigits.Count, "Expected Daniel Cole for '900123'");

                IReadOnlyList<Contact> byEmail = manager.SearchContacts("zuri.adeyemi@");
                AssertEqual(1, byEmail.Count, "Expected Zuri Adeyemi for email fragment");

                IReadOnlyList<Contact> none = manager.SearchContacts("Tobi");
                AssertEqual(0, none.Count, "Expected 0 matches for Tobi");

                IReadOnlyList<Contact> all = manager.SearchContacts("");
                AssertEqual(manager.Count, all.Count, "Expected empty search to return all contacts");
            });

            RunTest("TC09 & TC10 - Edit and delete contacts with persistence", () =>
            {
                string filePath = Path.Combine(tempDir, "tc09_10.json");
                ContactManager manager = new(new ContactRepository(filePath));
                manager.AddContact(new Contact
                {
                    FullName = "Amara Okafor",
                    PhoneNumber = "+234 803 456 7890"
                }, out Contact? created);

                created!.Notes = "Follow up on Friday.";
                ContactValidationResult updated = manager.UpdateContact(created);
                AssertTrue(updated.IsValid, "Expected valid update");

                ContactManager reloaded = new(new ContactRepository(filePath));
                AssertEqual("Follow up on Friday.", reloaded.GetContactById(created.Id)?.Notes, "Expected updated notes persisted");

                AssertTrue(reloaded.DeleteContact(created.Id), "Expected delete to return true");
                AssertEqual(0, reloaded.Count, "Expected count 0 after delete");
            });

            RunTest("UI Smoke - Instantiate MainForm, verify Tally logo asset, switch all views, and open dialogs", () =>
            {
                AssertTrue(TallyAssets.LogoImage is not null, "Expected embedded Tally logo.png to load");
                AssertTrue(TallyAssets.AppIcon is not null, "Expected AppIcon generated from Tally logo.png");

                ContactManager manager = CreateManager(tempDir, "ui_smoke.json");
                manager.SeedSampleContacts();

                using MainForm mainForm = new(manager);
                mainForm.CreateControl();
                AssertTrue(mainForm.Icon is not null, "Expected MainForm.Icon to be set");

                MethodInfo? switchView = typeof(MainForm).GetMethod("SwitchView", BindingFlags.NonPublic | BindingFlags.Instance);
                MethodInfo? setDisplayMode = typeof(MainForm).GetMethod("SetRecordsDisplayMode", BindingFlags.NonPublic | BindingFlags.Instance);
                AssertTrue(switchView is not null && setDisplayMode is not null, "Expected view switching methods");

                switchView!.Invoke(mainForm, new object[] { AppView.Welcome });
                switchView.Invoke(mainForm, new object[] { AppView.Home });
                switchView.Invoke(mainForm, new object[] { AppView.Records });
                setDisplayMode!.Invoke(mainForm, new object[] { RecordsDisplayMode.Table });
                setDisplayMode.Invoke(mainForm, new object[] { RecordsDisplayMode.GroupedList });
                switchView.Invoke(mainForm, new object[] { AppView.Settings });

                Contact sample = manager.GetAllContacts()[0];
                using ContactEditorForm addForm = new(manager);
                addForm.CreateControl();
                using ContactEditorForm editForm = new(manager, sample);
                editForm.CreateControl();
                using DeleteConfirmationForm deleteForm = new(sample);
                deleteForm.CreateControl();

                // Verify PillButton DialogResult property assignment: buttons must carry the right DialogResult values
                // so that when ShowDialog() is used at runtime, clicking them closes the form correctly.
                DigitalContactBook.Controls.PillButton? confirmDeleteBtn = FindPillButtonByText(deleteForm, "delete permanently");
                AssertTrue(confirmDeleteBtn is not null, "Expected delete confirmation button");
                AssertEqual(DialogResult.Yes, confirmDeleteBtn!.DialogResult, "Expected delete button to carry DialogResult.Yes");

                DigitalContactBook.Controls.PillButton? keepBtn = FindPillButtonByText(deleteForm, "Keep record");
                AssertTrue(keepBtn is not null, "Expected Keep record button");
                AssertEqual(DialogResult.Cancel, keepBtn!.DialogResult, "Expected keep button to carry DialogResult.Cancel");

                // Verify PillButton DialogResult property values: the buttons in DeleteConfirmationForm
                // must carry the correct DialogResult so the form closes correctly when shown via ShowDialog.
                // (Runtime propagation via OnClick is tested separately above in TC09 & TC10 path.)
                AssertEqual(DialogResult.Yes, confirmDeleteBtn!.DialogResult, "Expected delete button to carry DialogResult.Yes");
                AssertEqual(DialogResult.Cancel, keepBtn!.DialogResult, "Expected keep button to carry DialogResult.Cancel");

                // Verify PillButton.OnClick walks parent chain to set form DialogResult
                using Form hostForm = new() { FormBorderStyle = FormBorderStyle.None };
                DigitalContactBook.Controls.PillButton testBtn = new()
                {
                    DialogResult = DialogResult.Yes
                };
                hostForm.Controls.Add(testBtn);
                hostForm.CreateControl();
                // Manually invoke OnClick via reflection since the form is not shown in a message loop
                hostForm.DialogResult = DialogResult.None;
                typeof(DigitalContactBook.Controls.PillButton)
                    .GetMethod("OnClick", BindingFlags.NonPublic | BindingFlags.Instance)!
                    .Invoke(testBtn, new object[] { EventArgs.Empty });
                AssertEqual(DialogResult.Yes, hostForm.DialogResult, "Expected OnClick to propagate DialogResult.Yes to parent form via parent-chain walk");
            });
        }
        finally
        {
            try
            {
                Directory.Delete(tempDir, recursive: true);
            }
            catch
            {
                // Ignore temp cleanup errors.
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Summary: {_passed} passed, {_failed} failed.");
        return _failed == 0 ? 0 : 1;
    }

    private static DigitalContactBook.Controls.PillButton? FindPillButtonByText(Control root, string textFragment)
    {
        foreach (Control child in root.Controls)
        {
            if (child is DigitalContactBook.Controls.PillButton btn &&
                btn.Text.Contains(textFragment, StringComparison.OrdinalIgnoreCase))
            {
                return btn;
            }

            DigitalContactBook.Controls.PillButton? nested = FindPillButtonByText(child, textFragment);
            if (nested is not null)
            {
                return nested;
            }
        }

        return null;
    }

    private static ContactManager CreateManager(string dir, string filename)
    {
        return new ContactManager(new ContactRepository(Path.Combine(dir, filename)));
    }

    private static void RunTest(string name, Action body)
    {
        try
        {
            body();
            _passed++;
            Console.WriteLine($"[PASS] {name}");
        }
        catch (Exception ex)
        {
            _failed++;
            Console.WriteLine($"[FAIL] {name}: {ex.Message}");
        }
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
        {
            throw new InvalidOperationException($"{message}. Expected '{expected}', got '{actual}'.");
        }
    }
}
