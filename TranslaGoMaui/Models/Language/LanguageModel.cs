namespace TranslaGoMaui.Models;

public class LanguageModel{
    public string Code { get; set; } = string.Empty; 
    public string Name { get; set; } = string.Empty; 

    public override string ToString() => Name; 
}