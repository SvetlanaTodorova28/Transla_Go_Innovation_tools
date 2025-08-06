using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface IFastApiSpeechService{
    Task<ResultModel<RecogniseSpeechResponseDto>> TranscribeAsync(RecogniseSpeechRequestDto dto);
}