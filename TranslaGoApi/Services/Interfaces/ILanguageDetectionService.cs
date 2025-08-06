namespace TranslaGoApi.Services.Interfaces;

public interface ILanguageDetectionService{
    string PredictLanguage(string inputText);
}