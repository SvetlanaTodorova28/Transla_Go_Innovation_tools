

using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface IAzureSpeechService{
    Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeWithFallbackAsync(Stream audioStream);
}