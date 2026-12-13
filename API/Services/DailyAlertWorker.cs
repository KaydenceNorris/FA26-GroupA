using Microsoft.Extensions.Options;

namespace AllianceInventoryApi.Services
{
    // Runs in the background for as long as the API is running.
    // Sleeps until the configured time, sends the email once, then sleeps until tomorrow.
    public class DailyAlertWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IOptions<EmailSettings> _options;
        private readonly ILogger<DailyAlertWorker> _logger;

        public DailyAlertWorker(IServiceScopeFactory scopeFactory,IOptions<EmailSettings> options,ILogger<DailyAlertWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _options = options;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var current = DateTime.Now;
                var nextRun = DateTime.Today.Add(_options.Value.SendTime);
                if (nextRun <= current) nextRun = nextRun.AddDays(1);

                try
                {
                    await Task.Delay(nextRun - current, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                try
                {
                    // The database context is "scoped", so make a scope for each run.
                    using var scope = _scopeFactory.CreateScope();
                    var sender = scope.ServiceProvider.GetRequiredService<SendEmail>();
                    var result = await sender.SendAsync();
                    _logger.LogInformation("Daily low stock email: {Message}", result.Message);
                }
                catch (Exception ex)
                {
                    // Never let a mail failure crash the API.
                    _logger.LogError(ex, "Daily low stock email failed.");
                }

                // Pause a minute so the same time slot can never fire twice.
                try
                {
                    await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }
            }
        }
    }
}