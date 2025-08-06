namespace TranslaGoMaui.Domain.Services.Interfaces;

public interface IMainThreadInvoker{
    void InvokeOnMainThread(Action action);
    Task InvokeOnMainThreadAsync(Func<Task> action);
}