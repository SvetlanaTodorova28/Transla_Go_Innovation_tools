using System.Text.Json.Serialization;

namespace TranslaGoApi.Dtos.Translation;

public class RecogniseSpeechResponseDto{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    
    [JsonPropertyName("language")]
    public string Language{ get; set; }
}