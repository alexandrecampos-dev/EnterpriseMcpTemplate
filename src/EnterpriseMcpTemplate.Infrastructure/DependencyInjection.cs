using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Audit;
using EnterpriseMcpTemplate.Abstractions.Skills;
using EnterpriseMcpTemplate.Infrastructure.Options;
using EnterpriseMcpTemplate.Infrastructure.Persistence;
using EnterpriseMcpTemplate.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pgvector.EntityFrameworkCore;

namespace EnterpriseMcpTemplate.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
            ?? "Host=localhost;Port=5432;Database=enterprise_mcp_template;Username=postgres;Password=postgres";
        var aiPlatformOptions = configuration.GetSection(AiPlatformOptions.SectionName).Get<AiPlatformOptions>()
            ?? new AiPlatformOptions();

        services.AddOptions<AiPlatformOptions>()
            .Bind(configuration.GetSection(AiPlatformOptions.SectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<AiPlatformOptions>, AiPlatformOptionsValidator>();

        services.AddOptions<PersistenceOptions>()
            .Bind(configuration.GetSection(PersistenceOptions.SectionName))
            .ValidateOnStart();

        services.AddOptions<RagOptions>()
            .Bind(configuration.GetSection(RagOptions.SectionName))
            .ValidateOnStart();

        services.AddDbContext<KnowledgeDbContext>(options =>
            options.UseNpgsql(connectionString, builder => builder.UseVector()));

        services.AddSingleton<ProviderOptionsResolver>();
        services.AddAiProviderRuntime(aiPlatformOptions);
        services.AddScoped<IProviderRegistry, ConfiguredProviderRegistry>();
        services.AddScoped<IGuardrailPipeline, RuleBasedGuardrailPipeline>();
        services.AddScoped<IClaudeSkillGateway, NoOpClaudeSkillGateway>();
        services.AddScoped<IAuditTrailWriter, StructuredLoggerAuditTrailWriter>();
        services.AddScoped<IChatCompletionService, GuardedChatCompletionService>();
        services.AddScoped<ITextEmbeddingService, ProviderBackedTextEmbeddingService>();
        services.AddScoped<IRagKnowledgeService, PgvectorRagKnowledgeService>();
        services.AddScoped<IRagBlueprintService, RagBlueprintService>();

        return services;
    }
}
