using TranslaGoMaui.Domain.Models;
using TranslaGoMaui.Models;
using TranslaGoMaui.Models.SpeechToText;
using TranslaGoMaui.Models.Translation;

namespace TranslaGoMaui.Domain.Services.Interfaces;

public interface ITranslationService{
    Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeSpeechAsync(RecogniseSpeechRequestDto requestDto);
    Task<ResultModel<TranslateTextResponseDto>> TranslateTextAsync(TranslateTextRequestDto requestDto);
    Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechFromTextAsync(string text, string languageCode);
    Task<ResultModel<List<LanguageModel>>> GetSuggestedLanguagesAsync(double latitude, double longitude);
    
}