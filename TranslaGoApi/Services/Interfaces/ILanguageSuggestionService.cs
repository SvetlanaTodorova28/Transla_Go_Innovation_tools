using TranslaGoApi.Dtos.Language;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface ILanguageSuggestionService{
    Task<ResultModel<List<LanguageDto>>> GetOfficialLanguagesAsync(double latitude, double longitude);
}