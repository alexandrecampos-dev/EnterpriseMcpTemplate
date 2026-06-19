namespace EnterpriseMcpTemplate.Abstractions.Mcp;

public interface IMcpToolCatalog
{
    IReadOnlyCollection<IMcpTool> GetAll();
    IMcpTool? Find(string name);
}
