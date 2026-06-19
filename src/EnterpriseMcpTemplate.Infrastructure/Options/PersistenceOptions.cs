namespace EnterpriseMcpTemplate.Infrastructure.Options;

public sealed class PersistenceOptions
{
    public const string SectionName = "Persistence";

    public bool AutoApplyMigrations { get; set; }
    public int EmbeddingDimensions { get; set; } = 1536;
    public string Schema { get; set; } = "public";
}
