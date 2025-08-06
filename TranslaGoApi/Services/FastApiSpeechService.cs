using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Services;

public class FastApiSpeechService : IFastApiSpeechService
{
    private readonly IHttpClientFactory _httpClientFactory;


    public FastApiSpeechService(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<ResultModel<RecogniseSpeechResponseDto>> TranscribeAsync(RecogniseSpeechRequestDto dto)
    {
        var result = new ResultModel<RecogniseSpeechResponseDto>();

        try
        {
            dto.AudioStream.Position = 0; 

            using var content = new MultipartFormDataContent();
            using var streamContent = new StreamContent(dto.AudioStream);
            streamContent.Headers.ContentType = new MediaTypeHeaderValue("audio/wav");

            content.Add(streamContent, "audio", dto.Filename); 
            var whisperUrl = Environment.GetEnvironmentVariable("FASTAPI_WHISPER_URL");
            var response =  await _httpClientFactory.CreateClient().PostAsync(whisperUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var debug = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.UnprocessableEntity && debug.Contains("No speech detected"))
                {
                    result.Errors.Add("NO_SPEECH"); 
                }
                else
                {
                    result.Errors.Add($"FastAPI returned error: {response.StatusCode} - {debug}");
                }

                return result;
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var apiResult = JsonSerializer.Deserialize<RecogniseSpeechResponseDto>(responseContent);

            if (apiResult?.Text == null)
            {
                result.Errors.Add("FastAPI returned no result.");
                return result;
            }

            result.Data = new RecogniseSpeechResponseDto
            {
                Text = apiResult.Text
            };
        }
        catch (Exception ex)
        {
            result.Errors.Add($"FastAPI request failed: {ex.Message}");
        }

        return result;
    }
    
}
