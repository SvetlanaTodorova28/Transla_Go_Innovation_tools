using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using TranslaGoApi;
using TranslaGoApi.Dtos.Language;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;
using TranslaGoApi.Utilities;

public class LanguageSuggestionService : ILanguageSuggestionService
{
    private readonly IHttpClientFactory _httpClientFactory;

    public LanguageSuggestionService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ResultModel<List<LanguageDto>>> GetOfficialLanguagesAsync(double latitude, double longitude)
{
    var result = new ResultModel<List<LanguageDto>>();

    try
    {
        var openCageClient = _httpClientFactory.CreateClient("OpenCage");
        var openCageKey = Environment.GetEnvironmentVariable("OPEN_CAGE_KEY");
        string geoUrl = $"geocode/v1/json?q={latitude}+{longitude}&key={openCageKey}";
        var geoResponse = await openCageClient.GetAsync(geoUrl);
        var geoJson = await geoResponse.Content.ReadAsStringAsync();
        var geoDoc = JsonDocument.Parse(geoJson);

        var countryCode = geoDoc.RootElement
            .GetProperty("results")[0]
            .GetProperty("components")
            .GetProperty("country_code")
            .GetString();

        if (string.IsNullOrWhiteSpace(countryCode))
        {
            result.Errors.Add("Country code could not be determined from location.");
            return result;
        }

        var restCountriesClient = _httpClientFactory.CreateClient("RestCountries");
        var langResponse = await restCountriesClient.GetAsync($"v3.1/alpha/{countryCode}");
        var langJson = await langResponse.Content.ReadAsStringAsync();
        var langDoc = JsonDocument.Parse(langJson);

        var languages = langDoc.RootElement[0]
            .GetProperty("languages")
            .EnumerateObject()
            .Where(lang => !string.IsNullOrWhiteSpace(lang.Name) && !string.IsNullOrWhiteSpace(lang.Value.GetString()))
            .Select(lang => new LanguageDto
            {
                Code = LanguageMapper.GetIsoCode(lang.Value.GetString()) ?? string.Empty,
                Name = lang.Value.GetString() ?? string.Empty
            })
            .Where(dto => !string.IsNullOrWhiteSpace(dto.Code)) // filter unmapped
            .ToList();
        
        var allSupported = LanguageMapper.GetAllSupportedLanguages();
        
        var officialCodes = new HashSet<string>(languages.Select(l => l.Code));
        var extras = allSupported
            .Where(l => !officialCodes.Contains(l.Code))
            .Select(l => new LanguageDto
            {
                Code = l.Code,
                Name = l.Name
            })
            .ToList();
        result.Data = languages.Concat(extras).ToList();
    }
    catch (Exception ex)
    {
        result.Errors.Add($"Failed to retrieve languages: {ex.Message}");
    }

    return result;
}

}
