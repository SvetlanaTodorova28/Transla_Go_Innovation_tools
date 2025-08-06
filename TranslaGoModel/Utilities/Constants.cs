namespace TranslaGoModel.Utilities;

public class Constants{
    
    public const string DutchLanguage = "Dutch";
    public const string FrenchLanguage = "French";
    public const string GermanLanguage = "German";
    public const string SpanishLanguage = "Spanish";
    public const string BulgarianLanguage = "Bulgarian";
    
    
    
    private const string BasePath = "/Users/svetlanatodorova/Library/Mobile Documents/com~apple~CloudDocs/Leerstof/Graduaat/Innovatief";
    public const string FullPathFrench = $"{BasePath}/fr-en/europarl-v7.fr-en.fr";
    public const string FullPathDutch = $"{BasePath}/nl-en/europarl-v7.nl-en.nl";
    public const string FullPathGerman = $"{BasePath}/de-en/europarl-v7.de-en.de";
    public const string FullPathSpanish = $"{BasePath}/es-en/europarl-v7.es-en.es";
    public const string FullPathBulgarian = $"{BasePath}/bg-en/only-bulgarian.csv";
    public const string CleanedDataPath = "cleaned_data.csv";
    public const string ModelPath = "model.zip";

}