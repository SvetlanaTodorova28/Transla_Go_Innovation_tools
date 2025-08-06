using System.Text;
using System.Text.Json;
using TranslaGoApi.Dtos.TextToSpeech;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class CoquiTtsService:ICoquiTtsService{
    
    private readonly IHttpClientFactory _httpClientFactory;

    public CoquiTtsService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }
    public async Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechAsync(TextToSpeechRequestDto dto)
    {
        var result = new ResultModel<TextToSpeechResponseDto>();

        try
        {
            var jsonContent = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

            var ttsUrl = Environment.GetEnvironmentVariable("FASTAPI_TTS_URL");
            var response = await _httpClientFactory.CreateClient().PostAsync(ttsUrl, jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync();
                result.Errors.Add($"TTS API failed: {response.StatusCode}, Body: {errorBody}");
                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            using var jsonDoc = JsonDocument.Parse(responseContent);
            if (!jsonDoc.RootElement.TryGetProperty("audio_path", out var audioPathElement))
            {
                result.Errors.Add("TTS response did not contain 'audio_path'.");
                return result;
            }

            var audioPath = audioPathElement.GetString();
            if (string.IsNullOrWhiteSpace(audioPath))
            {
                result.Errors.Add("TTS response had empty 'audio_path'.");
                return result;
            }

            var fileName = Path.GetFileName(audioPath);
            var publicPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/audio", fileName);
            Directory.CreateDirectory(Path.GetDirectoryName(publicPath)!);
            File.Copy(audioPath, publicPath, overwrite: true);

            result.Data = new TextToSpeechResponseDto
            {
                AudioUrl = $"/audio/{fileName}"
            };
        }
        catch (Exception ex)
        {
            result.Errors.Add("TTS service exception: " + ex.Message);
        }

        return result;
    }

}