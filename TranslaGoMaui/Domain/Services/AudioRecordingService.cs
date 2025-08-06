using Plugin.Maui.Audio;
using TranslaGoMaui.Domain.Models;
using TranslaGoMaui.Domain.Services.Interfaces;
using TranslaGoMaui.Models.SpeechToText;

namespace TranslaGoMaui.Domain.Services
{
    public class AudioRecordingService : IAudioRecordingService
    {
        private readonly IAudioManager _audioManager;
        private IAudioRecorder? _recorder;
        private IAudioSource? _recordedAudioFile;

        public AudioRecordingService()
        {
            _audioManager = AudioManager.Current;
        }

        public async Task<ResultModel<(Stream Stream, string FileName)>> StartRecordingAsync()
        {
            var result = new ResultModel<(Stream, string)>();

            try
            {
                _recorder = _audioManager.CreateRecorder();
                await _recorder.StartAsync();
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Recording start error: {ex.Message}");
            }

            return result;
        }

        public async Task<ResultModel<RecogniseSpeechRequestDto>> StopRecordingAsync()
        {
            var result = new ResultModel<RecogniseSpeechRequestDto>();

            if (_recorder == null || !_recorder.IsRecording)
            {
                result.Errors.Add("No active recording to stop.");
                return result;
            }

            try
            {
                _recordedAudioFile = await _recorder.StopAsync();

                if (_recordedAudioFile == null)
                {
                    result.Errors.Add("Recording stopped but no audio file was returned.");
                    return result;
                }

                var stream = _recordedAudioFile.GetAudioStream();
                if (stream == null)
                {
                    result.Errors.Add("Audio stream could not be retrieved.");
                    return result;
                }

                var filename = $"recording_{DateTime.UtcNow:yyyyMMdd_HHmmss}.wav";

                result.Data = new RecogniseSpeechRequestDto(){
                    AudioStream = stream,
                    Filename = filename
                };
            }
            catch (Exception ex)
            {
                result.Errors.Add($"Recording stop error: {ex.Message}");
            }

            return result;
        }
    }
}
