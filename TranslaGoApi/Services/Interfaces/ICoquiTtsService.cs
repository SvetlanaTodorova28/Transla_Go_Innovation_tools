using TranslaGoApi.Dtos.TextToSpeech;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface ICoquiTtsService{
    Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechAsync(TextToSpeechRequestDto dto);

}