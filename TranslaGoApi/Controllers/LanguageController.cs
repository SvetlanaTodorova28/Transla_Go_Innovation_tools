using Microsoft.AspNetCore.Mvc;
using TranslaGoApi.Dtos.Language;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Controllers;

[ApiController]
[Route("api/language")]
public class LanguageController : ControllerBase
{
    private readonly ILanguageSuggestionService _languageSuggestionService;

    public LanguageController(ILanguageSuggestionService languageSuggestionService)
    {
        _languageSuggestionService = languageSuggestionService;
    }

    [HttpGet("official")]
    public async Task<IActionResult> GetOfficialLanguages([FromQuery] double lat, [FromQuery] double lon)
    {
        var result = await _languageSuggestionService.GetOfficialLanguagesAsync(lat, lon);

        return result.Success && result.Data != null
            ? Ok(result.Data)
            : BadRequest(result.Errors);
    }
}