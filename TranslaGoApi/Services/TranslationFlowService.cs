using Microsoft.Extensions.ML;
using TranslaGoApi.Dtos.TextToSpeech;
using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;
using TranslaGoApi.Services.Interfaces;
using TranslaGoModel.Model;

namespace TranslaGoApi.Services;

public class TranslationFlowService : ITranslationFlowService
{
    private readonly IFastApiSpeechService _fastApiSpeechService;
    private readonly IAzureTranslationService _azureTranslationService;
    private readonly PredictionEnginePool<LanguageData, LanguagePrediction> _languageEngine;
    private readonly ICoquiTtsService _coquiTtsService;

    public TranslationFlowService(
        IFastApiSpeechService fastApiSpeechService,
        IAzureTranslationService azureTranslationService,
        PredictionEnginePool<LanguageData, LanguagePrediction> languageEngine,
        ICoquiTtsService coquiTtsService
        )
    {
        _fastApiSpeechService = fastApiSpeechService;
        _azureTranslationService = azureTranslationService;
        _languageEngine = languageEngine;
        _coquiTtsService = coquiTtsService;
    }
    
  
public async Task<ResultModel<RecogniseSpeechResponseDto>> RecognizeSpeechAsync(IFormFile audio)
{
    var result = new ResultModel<RecogniseSpeechResponseDto>();
    var request = new RecogniseSpeechRequestDto(){
        AudioStream = audio.OpenReadStream(),
        Filename = audio.FileName
    };

    // 1. Transcribe
    var whisperResult = await _fastApiSpeechService.TranscribeAsync(request);

    if (whisperResult.Errors.Contains("NO_SPEECH"))
    {
        result.Errors.Add("NO_SPEECH");
        return result;
    }
    if (!whisperResult.Success)
    {
        result.Errors.Add("Speech recognition service failed. Please try again.");
        return result;
    }
    
    var recognizedText = whisperResult.Data.Text;

    // 2. Predict language
    var prediction = _languageEngine.Predict(new LanguageData { Text = recognizedText });
    var predictedLanguage = prediction?.PredictedLabel?.Trim('"');

    if (string.IsNullOrWhiteSpace(predictedLanguage))
    {
        result.Errors.Add("Language detection failed.");
        return result;
    }
    result.Data = new RecogniseSpeechResponseDto()
    {
        Text = recognizedText,
        Language = predictedLanguage
    };

    return result;
}


public async Task<ResultModel<TranslateTextResponseDto>> TranslateTextOnlyAsync(TranslateTextRequestDto dto)
{
    var result = new ResultModel<TranslateTextResponseDto>();

    var azureResult = await _azureTranslationService.TranslateTextAsync(dto);
    if (!azureResult.Success)
    {
        result.Errors.AddRange(azureResult.Errors);
        return result;
    }

    result.Data = azureResult.Data;
    return result;
}

public async Task<ResultModel<TextToSpeechResponseDto>> GenerateSpeechFromTextAsync(TextToSpeechRequestDto dto)
{
    var result = new ResultModel<TextToSpeechResponseDto>();

    if (string.IsNullOrWhiteSpace(dto.Text) || string.IsNullOrWhiteSpace(dto.Language))
    {
        result.Errors.Add("Text and language code are required.");
        return result;
    }

    var coquiResult = await _coquiTtsService.GenerateSpeechAsync(dto);

    if (!coquiResult.Success)
    {
        result.Errors.AddRange(coquiResult.Errors);
        return result;
    }

    result.Data = coquiResult.Data;
    return result;
}
}

