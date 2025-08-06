using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using TranslaGoMaui.Domain.Models;
using TranslaGoMaui.Domain.Services.Interfaces;
using TranslaGoMaui.Models;
using TranslaGoMaui.Models.SpeechToText;
using TranslaGoMaui.Models.Translation;

namespace TranslaGoMaui.Domain.Services;

public class TranslationService : ITranslationService
{
    private readonly HttpClient _httpClient;

    public TranslationService(IHttpClientFactory httpClientFactory)
    {
        _httpClient = httpClientFactory.CreateClient(GlobalConstants.HttpClient);
    }

    public async Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeSpeechAsync(RecogniseSpeechRequestDto requestDto)
    {
        var result = new ResultModel<RecogniseSpeechResponseDto>();

        try
        {
            using var content = new MultipartFormDataContent();
            requestDto.AudioStream.Position = 0;

            var fileContent = new StreamContent(requestDto.AudioStream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");
         
            content.Add(fileContent, "audio", requestDto.Filename);
           

            var response = await _httpClient.PostAsync("api/translate/recognize-audio", content);
            if (response.StatusCode == HttpStatusCode.UnprocessableEntity){
                result.Errors.Add("NO_SPEECH");
                return result;
            }
            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<RecogniseSpeechResponseDto>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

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
            var parsed = JsonSerializer.Deserialize<TranslateTextResponseDto>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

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
            var body = new TextToSpeechRequestDto
            {
                Text = text,
                Language = language
            };

            var jsonBody = JsonSerializer.Serialize(body);
            var httpContent = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/translate/text-to-speech", httpContent);

            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<TextToSpeechResponseDto>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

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
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                result.Errors.Add($"API Error: {response.StatusCode}");
                return result;
            }

            var json = await response.Content.ReadAsStringAsync();

            var languages = JsonSerializer.Deserialize<List<LanguageModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            result.Data = languages ?? new List<LanguageModel>();
        }
        catch (Exception ex)
        {
            result.Errors.Add($"Failed to fetch suggested languages: {ex.Message}");
        }

        return result;
    }
}
