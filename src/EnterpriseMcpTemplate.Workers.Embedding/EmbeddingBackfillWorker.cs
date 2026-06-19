using EnterpriseMcpTemplate.Abstractions.AI;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using EnterpriseMcpTemplate.Infrastructure.Options;

namespace EnterpriseMcpTemplate.Workers.Embedding;

public sealed class EmbeddingBackfillWorker : BackgroundService
{
    private readonly ILogger<EmbeddingBackfillWorker> _logger;
    private readonly IRagKnowledgeService _ragKnowledgeService;
    private readonly IOptions<RagOptions> _ragOptions;

    public EmbeddingBackfillWorker(
        ILogger<EmbeddingBackfillWorker> logger,
        IRagKnowledgeService ragKnowledgeService,
        IOptions<RagOptions> ragOptions)
    {
        _logger = logger;
        _ragKnowledgeService = ragKnowledgeService;
        _ragOptions = ragOptions;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var processed = await _ragKnowledgeService.BackfillEmbeddingsAsync(
                _ragOptions.Value.BackfillBatchSize,
                stoppingToken);
            _logger.LogInformation(
                "Embedding backfill cycle finished. Processed chunks: {Processed}",
                processed);

            await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
        }
    }
}
