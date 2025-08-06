using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Models;

namespace TranslaGoApi.Services.Interfaces;

public interface IAzureTranslationService{
    Task<ResultModel<TranslateTextResponseDto>> TranslateTextAsync(TranslateTextRequestDto dto);
}