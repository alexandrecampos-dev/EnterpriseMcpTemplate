using EnterpriseMcpTemplate.Domain.Common;

namespace EnterpriseMcpTemplate.Domain.Knowledge;

public sealed class KnowledgeCollection : BaseEntity
{
    private KnowledgeCollection()
    {
    }

    public KnowledgeCollection(string name, string ownerTenantId, string embeddingProfile)
    {
        InitializeIdentity();
        Name = name;
        OwnerTenantId = ownerTenantId;
        EmbeddingProfile = embeddingProfile;
    }

    public string Name { get; private set; } = string.Empty;
    public string OwnerTenantId { get; private set; } = string.Empty;
    public string EmbeddingProfile { get; private set; } = string.Empty;
}
