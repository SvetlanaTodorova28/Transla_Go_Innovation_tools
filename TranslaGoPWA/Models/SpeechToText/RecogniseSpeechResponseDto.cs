using System.Text.Json.Serialization;

namespace TranslaGoPWA.Models.SpeechToText;

public class RecogniseSpeechResponseDto{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    
    [JsonPropertyName("language")]
    public string Language{ get; set; }
}