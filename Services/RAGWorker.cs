using System.Threading.Channels;


namespace renjibackend.Services
{
    public class RAGWorker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<RAGWorker> _logger;

        public RAGWorker(
                IServiceScopeFactory scopeFactory,
                ILogger<RAGWorker> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var referencePlanService = scope.ServiceProvider
                    .GetRequiredService<ReferencePlansService>();

                //await referencePlanService.StoreVectorInQdrant(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Incident embedding process failed.");
            }
        }



    }
}
