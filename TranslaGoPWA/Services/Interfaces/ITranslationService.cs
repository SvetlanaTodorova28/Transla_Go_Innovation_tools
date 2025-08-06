using TranslaGoPWA.Models;
using TranslaGoPWA.Models.LanguageModel;
using TranslaGoPWA.Models.SpeechToText;
using TranslaGoPWA.Models.TextToSpeech;
using TranslaGoPWA.Models.Translation;

namespace TranslaGoPWA.Services.Interfaces;

public interface ITranslationService
{
    Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeSpeechAsync(Stream audioStream, string filename);
    
    Task<ResultModel<TranslateTextResponseDto>> TranslateTextAsync(TranslateTextRequestDto requestDto);
    
    Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechFromTextAsync(string text, string language);
    
    Task<ResultModel<List<LanguageModel>>> GetSuggestedLanguagesAsync(double latitude, double longitude);
}