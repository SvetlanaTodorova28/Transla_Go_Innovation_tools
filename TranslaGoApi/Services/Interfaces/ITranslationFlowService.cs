using TranslaGoApi.Dtos.TextToSpeech;
using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface ITranslationFlowService{
    Task<ResultModel<TranslateTextResponseDto>> TranslateTextOnlyAsync(TranslateTextRequestDto dto);
    Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeSpeechAsync(IFormFile audio);
    Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechFromTextAsync(TextToSpeechRequestDto dto);
}