using System.Text;
using System.Text.Json;
using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class AzureTranslationService : IAzureTranslationService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IAzureKeyService _keyService;

    public AzureTranslationService(
        IHttpClientFactory httpClientFactory,
        IAzureKeyService keyService)
    {
        _httpClientFactory = httpClientFactory;
        _keyService = keyService;
        
    }

    public async Task<ResultModel<TranslateTextResponseDto>> TranslateTextAsync(TranslateTextRequestDto dto)
    {
        var result = new ResultModel<TranslateTextResponseDto>();

        try
        {
            var keyResult = await _keyService.GetKeyAsync(GlobalConstants.Translation);
            var region = Environment.GetEnvironmentVariable("AZURE_REGION");
            if (!keyResult.Success || string.IsNullOrWhiteSpace(keyResult.Data))
            {
                result.Errors.Add("Translation API key is missing or invalid.");
                return result;
            }

            var client = _httpClientFactory.CreateClient("AzureTranslator");

            client.DefaultRequestHeaders.Clear();
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", keyResult.Data);
            client.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Region", region);

            var requestBody = new[] { new { Text = dto.OriginalText } };
            var jsonContent = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await client.PostAsync($"translate?api-version=3.0&to={dto.ToLanguageCode}", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"Translation failed: {response.StatusCode}");
                return result;
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine(dto.OriginalText);
            var doc = JsonDocument.Parse(json);
            var translated = doc.RootElement[0]
                .GetProperty("translations")[0]
                .GetProperty("text")
                .GetString();

            result.Data = new TranslateTextResponseDto
            {
                TranslatedText = translated ?? string.Empty
            };

        }
        catch (Exception ex)
        {
            result.Errors.Add($"Error during translation: {ex.Message}");
        }

        return result;
    }
}
