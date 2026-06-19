namespace EnterpriseMcpTemplate.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAtUtc { get; protected set; }
    public DateTime? UpdatedAtUtc { get; protected set; }

    protected void InitializeIdentity()
    {
        Id = Guid.NewGuid();
        CreatedAtUtc = DateTime.UtcNow;
    }

    protected void Touch()
    {
        UpdatedAtUtc = DateTime.UtcNow;
    }
}
