namespace TranslaGoMaui.Domain.Models;

public class ResultModel<T>
{
    public T? Data { get; set; }
    public bool IsSuccess => Errors.Count == 0;
    public List<string> Errors { get; set; } = new();
    public ResultModel(){}
}