namespace TranslaGoApi.Utilities;

public static class LanguageMapper
{
    private static readonly Dictionary<string, string> IsoToModelLabel = new()
    {
        { "bg", "Bulgarian" },
        { "hr", "Croatian" },
        { "cs", "Czech" },
        { "da", "Danish" },
        { "nl", "Dutch" },
        { "en", "English" }, 
        { "et", "Estonian" },
        { "fi", "Finnish" },
        { "fr", "French" },
        { "de", "German" },
        { "el", "Greek" },
        { "hu", "Hungarian" },
        { "ga", "Irish" },
        { "it", "Italian" },
        { "lv", "Latvian" },
        { "lt", "Lithuanian" },
        { "mt", "Maltese" },
        { "pl", "Polish" },
        { "pt", "Portuguese" },
        { "ro", "Romanian" },
        { "sk", "Slovak" },
        { "sl", "Slovenian" },
        { "es", "Spanish" },
        { "sv", "Swedish" }
    };

    private static readonly Dictionary<string, string> ModelLabelToIso = IsoToModelLabel
        .ToDictionary(kvp => kvp.Value, kvp => kvp.Key);

    public static string? GetModelLabel(string isoCode)
    {
        return IsoToModelLabel.TryGetValue(isoCode, out var label) ? label : null;
    }

    public static string? GetIsoCode(string modelLabel)
    {
        return ModelLabelToIso.TryGetValue(modelLabel, out var iso) ? iso : null;
    }
    public static IEnumerable<(string Code, string Name)> GetAllSupportedLanguages() =>
        IsoToModelLabel.Select(kvp => (kvp.Key, kvp.Value));
}
