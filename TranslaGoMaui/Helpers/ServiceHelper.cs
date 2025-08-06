namespace TranslaGoMaui.Helpers;

public static class ServiceHelper
{
    public static T GetService<T>() where T : class
        => App.Services.GetService<T>() ?? throw new InvalidOperationException($"Service {typeof(T)} not registered.");
}