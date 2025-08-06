using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TranslaGoMaui.Domain.Services.Interfaces;
using Plugin.Maui.Audio;
using TranslaGoMaui.Models;
using TranslaGoMaui.Models.SpeechToText;
using TranslaGoMaui.Models.Translation;
using TranslaGoMaui.Resources.Localization;

namespace TranslaGoMaui.ViewModels;

public partial class TranslationViewModel : ObservableObject
{
    private readonly IAudioRecordingService _audioRecordingService;
    private readonly ITranslationService _translationService;
    private readonly IMainThreadInvoker _mainThreadInvoker;
    private CancellationTokenSource? _listeningAnimationCts;

    [ObservableProperty] private bool isRecognizing;
    [ObservableProperty] private bool isTranslating;
    [ObservableProperty] private string listeningButtonText = PublicResources.StartSpeaking;
    [ObservableProperty] private Color listeningButtonBackgroundColor = (Color)Application.Current.Resources["AccentLightBlue"];
    [ObservableProperty] private bool isListening;
    [ObservableProperty] private bool isSpeaking;
    [ObservableProperty] private string recognizedText;
    [ObservableProperty] private string detectedLanguage;
    [ObservableProperty] private ObservableCollection<LanguageModel> suggestedLanguages = new();
    [ObservableProperty] private LanguageModel selectedTargetLanguage;
    [ObservableProperty] private string translatedText;

    private Stream _audioStream;
    private string _audioFilename;
    private Microsoft.Maui.Devices.Sensors.Location? _cachedLocation;

    public bool IsNotListening => !IsListening;

    partial void OnIsListeningChanged(bool oldValue, bool newValue) => OnPropertyChanged(nameof(IsNotListening));

    public TranslationViewModel(
        IAudioRecordingService audioRecordingService,
        ITranslationService translationService,
        IMainThreadInvoker mainThreadInvoker)
    {
        _audioRecordingService = audioRecordingService;
        _translationService = translationService;
        _mainThreadInvoker = mainThreadInvoker;
    }

    public async Task InitializeSuggestedLanguagesAsync()
    {
        try
        {
            var location = await Geolocation.Default.GetLocationAsync();
            if (location == null)
            {
                await ShowErrorAsync(PublicResources.LocationNotAvailable);
                return;
            }

            _cachedLocation = location;

            var result = await _translationService.GetSuggestedLanguagesAsync(location.Latitude, location.Longitude);
            if (result.IsSuccess && result.Data.Any())
            {
                var languageList = result.Data
                    .Select(dto => new LanguageModel { Code = dto.Code, Name = dto.Name })
                    .ToList();
                SuggestedLanguages = new ObservableCollection<LanguageModel>(languageList);
                SelectedTargetLanguage = SuggestedLanguages.FirstOrDefault();
            }
            else
            {
                await ShowErrorsAsync(result.Errors, PublicResources.FailedToLoadLanguages);
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"Initialization error: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ToggleListeningAsync()
    {
        if (IsListening)
            await StopListeningAsync();
        else
            await StartListeningAsync();
    }

    [RelayCommand]
    private async Task StartListeningAsync()
    {
        var recordResult = await _audioRecordingService.StartRecordingAsync();
        if (!recordResult.IsSuccess)
        {
            await ShowErrorsAsync(recordResult.Errors, PublicResources.RecordingFailed);
            return;
        }

        IsListening = true;
        IsRecognizing = true;
        _listeningAnimationCts?.Cancel();
        _listeningAnimationCts = new CancellationTokenSource();
        _ = AnimateListeningButtonAsync(_listeningAnimationCts.Token);
        ListeningButtonText = PublicResources.StopSpeaking;
        ListeningButtonBackgroundColor = Colors.Red;
    }

    [RelayCommand]
    private async Task StopListeningAsync()
    {
        var stopResult = await _audioRecordingService.StopRecordingAsync();

        if (!stopResult.IsSuccess || stopResult.Data.AudioStream == null)
        {
            await ShowErrorsAsync(stopResult.Errors, PublicResources.StopRecordingFailed);
            return;
        }

        _audioStream = stopResult.Data.AudioStream;
        _audioFilename = stopResult.Data.Filename;
        IsListening = false;
        IsRecognizing = true;
        ListeningButtonText = PublicResources.StartSpeaking;
        ListeningButtonBackgroundColor = (Color)Application.Current.Resources["AccentLightBlue"];
        _listeningAnimationCts?.Cancel();
        _listeningAnimationCts = null;

        try{
            var request = new RecogniseSpeechRequestDto(){
                AudioStream = _audioStream,
                Filename = _audioFilename
            };
            var recognitionResult = await _translationService.RecognizeSpeechAsync(request);

            if (recognitionResult.IsSuccess && recognitionResult.Data != null)
            {
                    
                if (!string.IsNullOrWhiteSpace(recognitionResult.Data.Text))
                    RecognizedText = recognitionResult.Data.Text;

                if (!string.IsNullOrWhiteSpace(recognitionResult.Data.Language))
                    DetectedLanguage = recognitionResult.Data.Language;
            }
            else
            {
                if (recognitionResult.Errors.Any(e => e == "NO_SPEECH"))
                {
                    await ShowErrorAsync(PublicResources.NoSpeech);
                }
                else
                {
                    await ShowErrorsAsync(recognitionResult.Errors, PublicResources.RecordingFailed);
                }
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAsync($"Exception: {ex.Message}");
        }
        finally
        {
            IsRecognizing = false;
        }
    }
    
    [RelayCommand]
    private async Task TranslateAsync()
    {
        if (string.IsNullOrWhiteSpace(RecognizedText) || string.IsNullOrWhiteSpace(SelectedTargetLanguage.Code))
        {
            await ShowErrorAsync(PublicResources.PleaseEnterTextAndLanguage);
            return;
        }

        IsTranslating = true;
        var request = new TranslateTextRequestDto{
            OriginalText = RecognizedText,
            ToLanguageCode = SelectedTargetLanguage.Code
        };

        var translationResult = await _translationService.TranslateTextAsync(request);

        if (translationResult.IsSuccess)
        {
            TranslatedText = translationResult.Data.TranslatedText;
        }
        else
        {
            await ShowErrorsAsync(translationResult.Errors, PublicResources.TranslationFailed);
        }
        IsTranslating = false;
    }

    [RelayCommand]
    private async Task SpeakTranslationAsync()
    {
        if (string.IsNullOrWhiteSpace(TranslatedText) || string.IsNullOrWhiteSpace(SelectedTargetLanguage.Code))
        {
            await ShowErrorAsync(PublicResources.PleaseTranslateFirst);
            return;
        }

        var ttsResult = await _translationService.GenerateSpeechFromTextAsync(TranslatedText, SelectedTargetLanguage.Code);

        if (ttsResult.IsSuccess && ttsResult.Data?.AudioUrl != null)
        {
            try{
                IsSpeaking = true;
                var audioUrl = $"{GlobalConstants.Base}{ttsResult.Data.AudioUrl}";

                using var httpClient = new HttpClient();
                var audioBytes = await httpClient.GetByteArrayAsync(audioUrl);
                var audioStream = new MemoryStream(audioBytes);
                var player = new AudioManager().CreatePlayer(audioStream);
                player.Play();
                while (player.IsPlaying)
                    await Task.Delay(100);
            }
            catch (Exception ex){
                await ShowErrorAsync($"Failed to load or play audio: {ex.Message}");
            }
            finally{
                IsSpeaking = false;
            }
        }
        else
        {
            await ShowErrorsAsync(ttsResult.Errors, "Failed to synthesize speech.");
        }
    }

    private async Task ShowErrorsAsync(List<string> errors, string title)
    {
        var message = errors.Any() ? string.Join("\n", errors) : PublicResources.UnknownError;
        await Application.Current.MainPage.DisplayAlert(title, message, "OK");
    }

    private async Task ShowErrorAsync(string message)
    {
        await Application.Current.MainPage.DisplayAlert("Error", message, "OK");
    }

    private async Task AnimateListeningButtonAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await _mainThreadInvoker.InvokeOnMainThreadAsync(async () =>
                {
                    await Shell.Current.CurrentPage.FindByName<Button>("ListeningButton")?.ScaleTo(1.1, 300, Easing.CubicInOut);
                    await Shell.Current.CurrentPage.FindByName<Button>("ListeningButton")?.ScaleTo(1.0, 300, Easing.CubicInOut);
                });
                await Task.Delay(100, token);
            }
        }
        catch (TaskCanceledException)
        {
        }
    }
}

