namespace TranslaGoApi.Dtos.Translation;

public class TranslateTextRequestDto{
    public string OriginalText { get; set; }
    public string ToLanguageCode { get; set; }
}