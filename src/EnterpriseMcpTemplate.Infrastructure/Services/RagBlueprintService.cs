using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Skills;
using EnterpriseMcpTemplate.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class RagBlueprintService : IRagBlueprintService
{
    private readonly IProviderRegistry _providerRegistry;
    private readonly IClaudeSkillGateway _claudeSkillGateway;
    private readonly IOptions<AiPlatformOptions> _options;
    private readonly IOptions<PersistenceOptions> _persistenceOptions;
    private readonly IOptions<RagOptions> _ragOptions;

    public RagBlueprintService(
        IProviderRegistry providerRegistry,
        IClaudeSkillGateway claudeSkillGateway,
        IOptions<AiPlatformOptions> options,
        IOptions<PersistenceOptions> persistenceOptions,
        IOptions<RagOptions> ragOptions)
    {
        _providerRegistry = providerRegistry;
        _claudeSkillGateway = claudeSkillGateway;
        _options = options;
        _persistenceOptions = persistenceOptions;
        _ragOptions = ragOptions;
    }

    public async Task<object> DescribeAsync(CancellationToken cancellationToken = default)
    {
        var providers = await _providerRegistry.ListAsync(cancellationToken);
        var skills = await _claudeSkillGateway.ListAsync(cancellationToken);

        return new
        {
            transport = "Official MCP SDK over stdio + tools",
            vectorStore = "PostgreSQL + pgvector",
            embeddingDimensions = _persistenceOptions.Value.EmbeddingDimensions,
            defaultChatProvider = _options.Value.DefaultChatProvider,
            defaultEmbeddingProvider = _options.Value.DefaultEmbeddingProvider,
            providers,
            claudeSkills = skills,
            rag = new
            {
                _ragOptions.Value.ChunkSizeWords,
                _ragOptions.Value.ChunkOverlapWords,
                _ragOptions.Value.DefaultTopK,
                _ragOptions.Value.BackfillBatchSize
            },
            guardrails = new
            {
                _options.Value.Guardrails.MaxPromptTokens,
                _options.Value.Guardrails.MaxRetrievedContextTokens,
                _options.Value.Guardrails.AllowedToolPrefixes
            }
        };
    }
}
