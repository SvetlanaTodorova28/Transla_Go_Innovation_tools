namespace TranslaGoMaui.Models.SpeechToText;

public class RecogniseSpeechRequestDto{
    public Stream AudioStream{ get; set; }
    public string Filename{ get; set; }
}