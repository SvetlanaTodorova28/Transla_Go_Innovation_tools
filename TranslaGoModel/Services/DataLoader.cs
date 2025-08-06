
using TranslaGoModel.Model;

public class DataLoader
{
    public static List<LanguageData> LoadDataset(string filePath, string language)
    {
        List<LanguageData> dataset = new List<LanguageData>();

        var lines = File.ReadAllLines(filePath);

        foreach (var line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line)) 
            {
                string cleanedText = DataCleaner.CleanText(line); 
                dataset.Add(new LanguageData { Text = cleanedText, Language = language });
            }
        }

        return dataset;
    }
}