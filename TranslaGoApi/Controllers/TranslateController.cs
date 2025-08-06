using Microsoft.AspNetCore.Mvc;
using TranslaGoApi.Dtos.TextToSpeech;
using TranslaGoApi.Dtos.Translation;
using TranslaGoApi.Services.Interfaces;

namespace TranslaGoApi.Controllers;

[ApiController]
[Route("api/translate")]
public class TranslateController : ControllerBase
{
    private readonly ITranslationFlowService _translationFlowService;

    public TranslateController(ITranslationFlowService translationFlowService)
    {
        _translationFlowService = translationFlowService;
    }
    
    
    [HttpPost("recognize-audio")]
    public async Task<IActionResult> RecognizeSpeech(
        [FromForm] IFormFile audio)
    {
        if (audio == null || audio.Length == 0)
            return BadRequest("Audio file is missing.");

        var result = await _translationFlowService.RecognizeSpeechAsync(audio);

        if (result.Success)
        {
            return Ok(result.Data);
        }
        if (result.Errors.Contains("NO_SPEECH"))
        {
            return StatusCode(StatusCodes.Status422UnprocessableEntity, new { Error = "NO_SPEECH" });
        }

        return BadRequest(result.Errors);
    }
    
    [HttpPost("translate-text")]
    public async Task<IActionResult> TranslateText([FromBody] TranslateTextRequestDto requestDto)
    {
        if (string.IsNullOrWhiteSpace(requestDto.OriginalText) || string.IsNullOrWhiteSpace(requestDto.ToLanguageCode))
            return BadRequest("Text and target language must be provided.");

        var result = await _translationFlowService.TranslateTextOnlyAsync(requestDto);
        return result.Success ? Ok(result.Data) : BadRequest(result.Errors);
    }
    
    [HttpPost("text-to-speech")]
    public async Task<IActionResult> TextToSpeech([FromBody] TextToSpeechRequestDto requestDto)
    {
        if (string.IsNullOrWhiteSpace(requestDto.Text))
            return BadRequest("Text is required for TTS.");

        var ttsResult = await _translationFlowService.GenerateSpeechFromTextAsync(requestDto);

        return ttsResult.Success ? Ok(ttsResult.Data) : BadRequest(ttsResult.Errors);
    }
}