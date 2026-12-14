using System.Globalization;
using System.Text.Json;

namespace liidimittari.Services;

public sealed class UiLanguageService
{
    private static readonly CultureInfo FiCulture = new("fi-FI");
    private static readonly CultureInfo EnCulture = new("en-US");
    private readonly Dictionary<string, Dictionary<string, string>> _translations;

    public UiLanguageService(IHostEnvironment environment)
    {
        var translationsPath = Path.Combine(environment.ContentRootPath, "translations.json");
        var translationsJson = File.ReadAllText(translationsPath);
        _translations = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(translationsJson)
            ?? throw new InvalidOperationException($"The translation file '{translationsPath}' does not contain a valid translation object.");
    }

    public event Action? OnChange;

    public CultureInfo Culture { get; private set; } = FiCulture;
    public bool IsFinnish => Culture.Name.StartsWith("fi", StringComparison.OrdinalIgnoreCase);

    public void UseFinnish() => UseLanguage(FiCulture.Name);

    public void UseEnglish() => UseLanguage(EnCulture.Name);

    public void UseLanguage(string cultureName)
    {
        var culture = CultureInfo.GetCultureInfo(cultureName);
        if (Culture.Name == culture.Name) return;

        Culture = culture;
        OnChange?.Invoke();
    }

    public string T(string key)
    {
        var languageCode = Culture.TwoLetterISOLanguageName;
        if (_translations.TryGetValue(languageCode, out var translations)
            && translations.TryGetValue(key, out var translation))
        {
            return translation;
        }

        if (_translations.TryGetValue("en", out var englishTranslations)
            && englishTranslations.TryGetValue(key, out var englishTranslation))
        {
            return englishTranslation;
        }

        return key;
    }
}
