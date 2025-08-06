using System;
using Microsoft.ML;
using Microsoft.ML.Transforms.Text;
using TranslaGoModel;
using TranslaGoModel.Model;
using TranslaGoModel.Utilities;
using Constants = TranslaGoModel.Utilities.Constants;


class Program
{
    //this class provides a way to create components for data preparation, feature engineering, training, prediction, and model evaluation
    private static MLContext mlContext = new MLContext(seed: 42);
    enum UserOption
    {
        PrepareData = 1,
        TrainModel,
        Predict
    }

    static void Main(string[] args)
    {
        Console.WriteLine("Kies een optie: 1 - Data voorbereiden, 2 - Model trainen, 3 - Predictions maken");
        if (Enum.TryParse(Console.ReadLine(), out UserOption choice))
        {
            switch (choice)
            {
                case UserOption.PrepareData:
                    PrepareAndSaveData();
                    break;
                case UserOption.TrainModel:
                    TrainModel();
                    break;
                case UserOption.Predict:
                    MakePrediction();
                    break;
            }
        }
        else
        {
            Console.WriteLine("Ongeldige keuze.");
        }
    }

    public static void PrepareAndSaveData()
    {
        Console.WriteLine("Data opschonen...");
        try
        {
            List<LanguageData> cleanedData = DataLoader.LoadDataset(Constants.FullPathDutch, Constants.DutchLanguage);
            cleanedData.AddRange(DataLoader.LoadDataset(Constants.FullPathFrench, Constants.FrenchLanguage));
            cleanedData.AddRange(DataLoader.LoadDataset(Constants.FullPathGerman, Constants.GermanLanguage));
            cleanedData.AddRange(DataLoader.LoadDataset(Constants.FullPathSpanish, Constants.SpanishLanguage));
            cleanedData.AddRange(DataLoader.LoadDataset(Constants.FullPathBulgarian, Constants.BulgarianLanguage));

            foreach (var item in cleanedData)
            {
                item.Text = DataCleaner.CleanText(item.Text);
            }

            DataCleaner.SaveCleanedData(cleanedData, Constants.CleanedDataPath);
            Console.WriteLine($"Dataset opgeschoond en opgeslagen als {Constants.CleanedDataPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Er is een fout opgetreden: {ex.Message}");
        }
    }

    public static void TrainModel()
    {
        //This line loads the dataset from a CSV file specified by Constants.CleanedDataPath.
        //The data is expected to have a header and is separated by commas.
        //The data is loaded into an IDataView, which is a flexible, efficient way to describe tabular data in ML.NET.
        //Gets the data loading and saving operations.
        IDataView dataView = mlContext.Data.LoadFromTextFile<LanguageData>(
            path: Constants.CleanedDataPath,
            hasHeader: true,
            separatorChar: ','
        );
    //previews the data to display the column names in the console. It helps verify that the data is loaded correctly.
        var preview = dataView.Preview();
        Console.WriteLine($"Columns in DataView: {string.Join(", ", preview.Schema.Select(c => c.Name))}");

        //The data is split into training and test sets with an 80-20 ratio.
        //This is a common practice to evaluate the model's performance on unseen data.
        var splitData = mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);
        IDataView trainingData = splitData.TrainSet;
        IDataView testData = splitData.TestSet;

        //This pipeline processes the data by:
        // Mapping the Language column to a key type for classification.
        // Tokenizing the Text column into words["ik","ben","moe"].
        // Removing default stop words from the tokens("de","het","en").
        // Featurizing the text using both word and character n-grams, with specific configurations for n-gram length and weighting.
        //This configuration turns each sentence into a numeric vector(list of numbers) that the model can understand.
        // It uses both word-based patterns like bigrams and character-level patterns like trigrams.
        // Words are weighted using TF-IDF, so rare but important expressions stand out.
        // Characters are just counted — which is usually enough to pick up language-specific spellings.
        //L2 normalization ensures that feature vectors for all inputs have the same length.
        // This prevents the model from being biased toward longer sentences and keeps the focus on the actual word and
        // character patterns.
        var dataProcessPipeline = 
            mlContext.Transforms.Conversion.MapValueToKey("Label", "Language")
            .Append(mlContext.Transforms.Text.TokenizeIntoWords("Tokens", "Text"))  
            .Append(mlContext.Transforms.Text.RemoveDefaultStopWords("Tokens")) 
            .Append(mlContext.Transforms.Text.FeaturizeText(
                outputColumnName: "Features",
                inputColumnNames: new[] { "Tokens" },
                options: new TextFeaturizingEstimator.Options
                {
                    WordFeatureExtractor = new WordBagEstimator.Options
                    {
                        NgramLength = 2,
                        UseAllLengths = true,
                        Weighting = NgramExtractingEstimator.WeightingCriteria.TfIdf 
                    },
                    CharFeatureExtractor = new WordBagEstimator.Options
                    {
                        NgramLength = 3,
                        UseAllLengths = true
                    },
                Norm = TextFeaturizingEstimator.NormFunction.L2
            }));

        //mlContext.MulticlassClassification.Trainers provides various trainers for multiclass classification, and LbfgsMaximumEntropy is one of them. It uses the Limited-memory Broyden–Fletcher–Goldfarb–Shanno (LBFGS) optimization algorithm to train a maximum entropy model,
        //which is suitable for multiclass classification problems (multiple categories => multiple languages).
        //"Label" is the name of the column in the dataset that contains the labels (or categories) that the model is trying to predict.
        //"Features" is the name of the column that contains the feature vectors, which are the inputs to the model.
        //combine the preprocessing steps with the training algorithm into one pipeline.
        // After prediction, it  converts the predicted index back into the actual language label.
        // Trains the full pipeline (including preprocessing and the classifier) using the training dataset
        // Applies the trained model to the test dataset to generate predictions
        // Evaluates the model's performance on the test dataset using metrics like accuracy, precision, and recall.    '
        // Evaluates the model's performance on the test dataset using metrics like accuracy, precision, and recall.    '

       var trainer = mlContext.MulticlassClassification.Trainers.LbfgsMaximumEntropy("Label", "Features");
       var trainingPipeline = dataProcessPipeline.Append(trainer)
            .Append(mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));
        var trainedModel = trainingPipeline.Fit(trainingData);
        var predictions = trainedModel.Transform(testData);
        var metrics = mlContext.MulticlassClassification.Evaluate(predictions, "Label", "Score");

        Console.WriteLine($"MicroAccuracy: {metrics.MicroAccuracy:0.###}; MacroAccuracy: {metrics.MacroAccuracy:0.###}");
        
        var modelPath = Constants.ModelPath;
        
        mlContext.Model.Save(trainedModel, trainingData.Schema, modelPath);
        Console.WriteLine($"Model opgeslagen in {modelPath}");
    }

    // Loads the trained model from the file.   
    // This is the schema of the input data that the model expects.
    // Creates a prediction engine from the loaded model.    ''

    public static void MakePrediction(){
        ITransformer loadedModel;
        using (var stream = new FileStream(Constants.ModelPath, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            loadedModel = mlContext.Model.Load(stream, out var modelInputSchema);
        }
        var predEngine = mlContext.Model.CreatePredictionEngine<LanguageData, LanguagePrediction>(loadedModel);
       var sampleData = new LanguageData { Text = "Съжалявам, къде мога да оставя палетите, моля?" };
       //var sampleData = new LanguageData { Text = "Excusez-moi, où puis-je déposer les palettes, s'il vous plaît ?" };
       // var sampleData = new LanguageData { Text = "Sorry, waar kan ik de pallets neerzetten, alstublieft?" };
       // var sampleData = new LanguageData { Text = "Entschuldigung, wo kann ich die Paletten abstellen, bitte?" };
        var prediction = predEngine.Predict(sampleData);
        Console.WriteLine($"Ingevoerde tekst :{sampleData.Text} Voorspelde taal: {prediction.PredictedLabel}");
    }
}
