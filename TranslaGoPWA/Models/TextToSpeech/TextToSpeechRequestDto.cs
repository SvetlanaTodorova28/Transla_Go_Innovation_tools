using System.Text.Json.Serialization;

namespace TranslaGoPWA.Models.TextToSpeech;
public class TextToSpeechRequestDto{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
    
    [JsonPropertyName("language")]
    public string Language { get; set; } = "en"; 
}