using Microsoft.Extensions.ML;
using Microsoft.ML;
using TranslaGoApi.Services.Interfaces;
using TranslaGoModel.Model;
using TranslaGoModel.Utilities;

namespace TranslaGoApi.Services;

public class LanguageDetectionService : ILanguageDetectionService
{
    private readonly PredictionEnginePool<LanguageData, LanguagePrediction> _predictionEngine;

    public LanguageDetectionService(PredictionEnginePool<LanguageData, LanguagePrediction> predictionEngine)
    {
        _predictionEngine = predictionEngine;
    }

    public string PredictLanguage(string inputText)
    {
        var input = new LanguageData { Text = inputText };
        var prediction = _predictionEngine.Predict(input);
        return prediction?.PredictedLabel;
    }
}

