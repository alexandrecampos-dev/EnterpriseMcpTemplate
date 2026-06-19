using EnterpriseMcpTemplate.Abstractions.Mcp;

namespace EnterpriseMcpTemplate.Application.Tools;

public sealed class McpToolCatalog : IMcpToolCatalog
{
    private readonly IReadOnlyDictionary<string, IMcpTool> _tools;

    public McpToolCatalog(IEnumerable<IMcpTool> tools)
    {
        _tools = tools.ToDictionary(tool => tool.Definition.Name, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyCollection<IMcpTool> GetAll() => _tools.Values
        .OrderBy(tool => tool.Definition.Name, StringComparer.OrdinalIgnoreCase)
        .ToArray();

    public IMcpTool? Find(string name) =>
        _tools.TryGetValue(name, out var tool) ? tool : null;
}
