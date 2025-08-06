using TranslaGoMaui.Domain.Models;
using TranslaGoMaui.Models;
using TranslaGoMaui.Models.SpeechToText;

namespace TranslaGoMaui.Domain.Services.Interfaces;

public interface IAudioRecordingService{
    Task<ResultModel<(Stream Stream, string FileName)>> StartRecordingAsync();
    Task<ResultModel<RecogniseSpeechRequestDto>> StopRecordingAsync();

}