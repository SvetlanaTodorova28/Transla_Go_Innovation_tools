

using System.Text.RegularExpressions;
using TranslaGoModel.Model;

public class DataCleaner
{
    private static readonly HashSet<string> stopWords = new HashSet<string>
    {
        "is", "the", "and", "a", "to"
    };

    public static string CleanText(string input)
    {
        input = input.ToLower();
        input = Regex.Replace(input, @"\d+", ""); 
        input = Regex.Replace(input, @"[\p{P}-[.]]", ""); 
        var words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        words = words.Where(word => !stopWords.Contains(word)).ToArray();

        
        input = string.Join(" ", words);

        return input.Trim();
    }
    
        public static void SaveCleanedData(List<LanguageData> data, string outputFile)
        {
            using (StreamWriter writer = new StreamWriter(outputFile))
            {
                writer.WriteLine("Text,Language");  
                foreach (var item in data)
                {
                    var escapedText = item.Text.Replace("\"", "\"\"");

                    writer.WriteLine($"\"{escapedText}\",\"{item.Language}\"");
                }
            }
        }
    }

