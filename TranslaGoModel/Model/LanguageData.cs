using Microsoft.ML.Data;

namespace TranslaGoModel.Model;

public class LanguageData{
    [LoadColumn(0)]
    public string Text;
    [LoadColumn(1)]
    public string Language;
}