using EnterpriseMcpTemplate.Abstractions.Mcp;
using EnterpriseMcpTemplate.Application.Tools;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace EnterpriseMcpTemplate.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddScoped<IMcpTool, SystemBlueprintTool>();
        services.AddScoped<IMcpTool, SystemProvidersTool>();
        services.AddScoped<IMcpTool, ChatCompleteTool>();
        services.AddScoped<IMcpTool, RagRegisterDocumentTool>();
        services.AddScoped<IMcpTool, RagSearchTool>();
        services.AddScoped<IMcpTool, ClaudeSkillsTool>();
        services.AddScoped<IMcpToolCatalog, McpToolCatalog>();

        return services;
    }
}
