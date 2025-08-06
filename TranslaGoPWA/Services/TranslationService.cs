// TranslationService.cs - Blazor WASM PWA version

using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using TranslaGoPWA.Models;
using TranslaGoPWA.Models.LanguageModel;
using TranslaGoPWA.Models.SpeechToText;
using TranslaGoPWA.Models.TextToSpeech;
using TranslaGoPWA.Models.Translation;
using TranslaGoPWA.Services.Interfaces;

namespace TranslaGoPWA.Services;

public class TranslationService:ITranslationService
{
    private readonly HttpClient _httpClient;

    public TranslationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeSpeechAsync(Stream audioStream, string filename)
    {
        var result = new ResultModel<RecogniseSpeechResponseDto>();

        try
        {
            audioStream.Position = 0;
            using var content = new MultipartFormDataContent();
            var fileContent = new StreamContent(audioStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
            content.Add(fileContent, "audio", filename);

            var response = await _httpClient.PostAsync("api/translate/recognize-audio", content);

            if (response.StatusCode == System.Net.HttpStatusCode.UnprocessableEntity)
            {
                result.Errors.Add("NO_SPEECH");
                return result;
            }

            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<RecogniseSpeechResponseDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (apiResult == null)
            {
                result.Errors.Add("Failed to deserialize API response.");
                return result;
            }

            result.Data = apiResult;
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Translation API error: {ex.Message}");
        }

        return result;
    }

    public async Task<ResultModel<TranslateTextResponseDto>> TranslateTextAsync(TranslateTextRequestDto requestDto)
    {
        var result = new ResultModel<TranslateTextResponseDto>();

        try
        {
            var jsonBody = JsonSerializer.Serialize(requestDto);
            var httpContent = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("api/translate/translate-text", httpContent);

            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var parsed = JsonSerializer.Deserialize<TranslateTextResponseDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (parsed == null || string.IsNullOrWhiteSpace(parsed.TranslatedText))
            {
                result.Errors.Add("Invalid translation response.");
                return result;
            }

            result.Data = parsed;
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Translation API error: {ex.Message}");
        }

        return result;
    }

    public async Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechFromTextAsync(string text, string language)
    {
        var result = new ResultModel<TextToSpeechResponseDto>();

        try
        {
            var body = new TextToSpeechRequestDto { Text = text, Language = language };
            var jsonBody = JsonSerializer.Serialize(body);
            var httpContent = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/translate/text-to-speech", httpContent);

            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<TextToSpeechResponseDto>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            result.Data = apiResult!;
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Text-to-speech API error: {ex.Message}");
        }
        return result;
    }

    public async Task<ResultModel<List<LanguageModel>>> GetSuggestedLanguagesAsync(double latitude, double longitude)
    {
        var result = new ResultModel<List<LanguageModel>>();

        try
        {
            var url = $"api/language/official?lat={latitude.ToString(CultureInfo.InvariantCulture)}&lon={longitude.ToString(CultureInfo.InvariantCulture)}";
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(url);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception during GET: " + ex.Message);
                result.Errors.Add("HttpClient threw: " + ex.Message);
                return result;
            }


            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var json = await response.Content.ReadAsStringAsync();
            Console.WriteLine("RAW RESPONSE: " + json); 
            var languages = JsonSerializer.Deserialize<List<LanguageModel>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            result.Data = languages ?? new List<LanguageModel>();
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to fetch suggested languages: {ex.Message}");
        }

        return result;
    }
}
