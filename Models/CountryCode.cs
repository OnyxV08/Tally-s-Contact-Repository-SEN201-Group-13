namespace DigitalContactBook.Models;

/// <summary>
/// Represents a country dial code entry used in the phone number picker.
/// </summary>
public sealed record CountryCode(string Flag, string Name, string Dial)
{
    /// <summary>Human-readable label shown in the dropdown, e.g. "🇳🇬 Nigeria (+234)".</summary>
    public string DropdownLabel => $"{Flag} {Name} ({Dial})";

    /// <summary>Compact label shown on the picker button, e.g. "🇳🇬 +234".</summary>
    public string ButtonLabel => $"{Flag} {Dial}";

    // -----------------------------------------------------------------------
    // Static catalog — 50 widely-used countries, sorted by name
    // -----------------------------------------------------------------------
    public static IReadOnlyList<CountryCode> All { get; } = new List<CountryCode>
    {
        new("🇦🇺", "Australia",             "+61"),
        new("🇦🇹", "Austria",               "+43"),
        new("🇧🇷", "Brazil",                "+55"),
        new("🇨🇦", "Canada",                "+1"),
        new("🇨🇳", "China",                 "+86"),
        new("🇩🇰", "Denmark",               "+45"),
        new("🇪🇬", "Egypt",                 "+20"),
        new("🇫🇷", "France",                "+33"),
        new("🇩🇪", "Germany",               "+49"),
        new("🇬🇭", "Ghana",                 "+233"),
        new("🇬🇷", "Greece",                "+30"),
        new("🇭🇰", "Hong Kong",             "+852"),
        new("🇮🇳", "India",                 "+91"),
        new("🇮🇩", "Indonesia",             "+62"),
        new("🇮🇷", "Iran",                  "+98"),
        new("🇮🇶", "Iraq",                  "+964"),
        new("🇮🇪", "Ireland",               "+353"),
        new("🇮🇱", "Israel",                "+972"),
        new("🇮🇹", "Italy",                 "+39"),
        new("🇯🇵", "Japan",                 "+81"),
        new("🇯🇴", "Jordan",                "+962"),
        new("🇰🇪", "Kenya",                 "+254"),
        new("🇲🇾", "Malaysia",              "+60"),
        new("🇲🇽", "Mexico",                "+52"),
        new("🇲🇦", "Morocco",               "+212"),
        new("🇳🇱", "Netherlands",           "+31"),
        new("🇳🇿", "New Zealand",           "+64"),
        new("🇳🇬", "Nigeria",               "+234"),
        new("🇳🇴", "Norway",                "+47"),
        new("🇵🇰", "Pakistan",              "+92"),
        new("🇵🇭", "Philippines",           "+63"),
        new("🇵🇱", "Poland",                "+48"),
        new("🇵🇹", "Portugal",              "+351"),
        new("🇷🇴", "Romania",               "+40"),
        new("🇷🇺", "Russia",                "+7"),
        new("🇸🇦", "Saudi Arabia",          "+966"),
        new("🇸🇬", "Singapore",             "+65"),
        new("🇿🇦", "South Africa",          "+27"),
        new("🇰🇷", "South Korea",           "+82"),
        new("🇪🇸", "Spain",                 "+34"),
        new("🇸🇪", "Sweden",                "+46"),
        new("🇨🇭", "Switzerland",           "+41"),
        new("🇹🇼", "Taiwan",                "+886"),
        new("🇹🇿", "Tanzania",              "+255"),
        new("🇹🇭", "Thailand",              "+66"),
        new("🇹🇷", "Turkey",                "+90"),
        new("🇺🇬", "Uganda",                "+256"),
        new("🇦🇪", "United Arab Emirates",  "+971"),
        new("🇬🇧", "United Kingdom",        "+44"),
        new("🇺🇸", "United States",         "+1"),
    }.AsReadOnly();

    /// <summary>Default to Nigeria (+234) since this is a Nigerian student project.</summary>
    public static CountryCode Default => All.First(c => c.Name == "Nigeria");
}
