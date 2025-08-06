
namespace TranslaGoApi.Services.Background
{
    public class AudioCleanupService : BackgroundService
    {
        private readonly ILogger<AudioCleanupService> _logger;
        private readonly string _audioDirectory;

        public AudioCleanupService(ILogger<AudioCleanupService> logger)
        {
            _logger = logger;
            _audioDirectory = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/audio");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Audio cleanup service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    CleanOldFiles();
                    _logger.LogInformation("Audio cleanup completed at: {Time}", DateTime.UtcNow);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during audio cleanup");
                }

                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }

            _logger.LogInformation("Audio cleanup service stopped.");
        }

        private void CleanOldFiles()
        {
            if (!Directory.Exists(_audioDirectory))
            {
                _logger.LogWarning("Audio directory does not exist: {Dir}", _audioDirectory);
                return;
            }

            var files = Directory.GetFiles(_audioDirectory, "*.wav");
            foreach (var file in files)
            {
                var creationTime = File.GetCreationTimeUtc(file);
                if ((DateTime.UtcNow - creationTime).TotalMinutes > 1)
                {
                    try
                    {
                        File.Delete(file);
                        Console.WriteLine($"Deleted old audio file: {Path.GetFileName(file)}");
                        _logger.LogInformation("Deleted old audio file: {File}", file);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to delete file: {File}", file);
                    }
                }
            }
        }
    }
}
