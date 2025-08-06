using System.Globalization;
using System.Resources;

namespace TranslaGoMaui.Resources.Localization;

public static class PublicResources
{
    public static string ChooseLanguage => Resources.ChooseLanguage;
    public static string StartSpeaking => Resources.StartSpeaking;
    public static string StopSpeaking => Resources.StopSpeaking;
    public static string Listening => Resources.Listening;
    public static string Translate => Resources.Translate;
    public static string Uploading => Resources.Uploading;
    public static string Translating => Resources.Translating;
    public static string Error => Resources.Error;
    public static string Listen => Resources.Listen;
    public static string UploadFailed => Resources.UploadFailed;
    public static string TranslationFailed => Resources.TranslationFailed;
    public static string LocationNotAvailable => Resources.LocationUnavailable;
    public static string FailedToLoadLanguages => Resources.FailedToLoadLanguages;
    public static string RecordingFailed => Resources.RecordingFailed;
    public static string StopRecordingFailed => Resources.StopRecordingFailed;
    public static string PleaseEnterTextAndLanguage => Resources.PleaseEnterTextAndLanguage;
    public static string PleaseTranslateFirst => Resources.PleaseTranslateFirst;
    public static string NoSpeech => Resources.NoSpeech;
    public static string UnknownError => Resources.UnknownError;

    public static ResourceManager ResourceManager => Resources.ResourceManager;
    public static CultureInfo Culture
    {
        get => Resources.Culture;
        set => Resources.Culture = value;
    }
}