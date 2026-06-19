using System.Threading.RateLimiting;
using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Mcp;
using EnterpriseMcpTemplate.Application;
using EnterpriseMcpTemplate.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHealthChecks();
builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(_ =>
        RateLimitPartition.GetFixedWindowLimiter(
            "api",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 60,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseRateLimiter();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapGet("/api/blueprint", async (IRagBlueprintService blueprintService, CancellationToken cancellationToken) =>
    Results.Ok(await blueprintService.DescribeAsync(cancellationToken)));
app.MapGet("/api/tools", (IMcpToolCatalog catalog) =>
    Results.Ok(catalog.GetAll().Select(tool => tool.Definition)));
app.MapPost("/api/chat/complete", async (
    ChatCompletionApiRequest request,
    IChatCompletionService chatCompletionService,
    CancellationToken cancellationToken) =>
{
    var result = await chatCompletionService.CompleteAsync(
        new ChatCompletionRequest(
            request.Prompt,
            request.SystemPrompt,
            request.ContextSnippets ?? [],
            request.RequestedTools ?? [],
            request.ProviderName),
        cancellationToken);

    return result.Allowed ? Results.Ok(result) : Results.BadRequest(result);
});
app.MapPost("/api/rag/documents", async (
    RegisterDocumentApiRequest request,
    IRagKnowledgeService ragKnowledgeService,
    CancellationToken cancellationToken) =>
{
    var result = await ragKnowledgeService.RegisterTextDocumentAsync(
        new RagDocumentRegistrationRequest(
            request.TenantId,
            request.CollectionName,
            request.Title,
            request.SourceUri,
            request.Content,
            request.ContentType ?? "text/plain",
            request.EmbeddingProviderName),
        cancellationToken);

    return Results.Ok(result);
});
app.MapPost("/api/rag/search", async (
    SearchKnowledgeApiRequest request,
    IRagKnowledgeService ragKnowledgeService,
    CancellationToken cancellationToken) =>
{
    var result = await ragKnowledgeService.SearchAsync(
        new RagSearchRequest(
            request.TenantId,
            request.CollectionName,
            request.Query,
            request.TopK ?? 5,
            request.EmbeddingProviderName,
            request.MaxDistance),
        cancellationToken);

    return Results.Ok(result);
});

app.Run();

public sealed record ChatCompletionApiRequest(
    string Prompt,
    string? SystemPrompt,
    string? ProviderName,
    string[]? ContextSnippets,
    string[]? RequestedTools);

public sealed record RegisterDocumentApiRequest(
    string TenantId,
    string CollectionName,
    string Title,
    string SourceUri,
    string Content,
    string? ContentType,
    string? EmbeddingProviderName);

public sealed record SearchKnowledgeApiRequest(
    string TenantId,
    string CollectionName,
    string Query,
    int? TopK,
    string? EmbeddingProviderName,
    double? MaxDistance);
