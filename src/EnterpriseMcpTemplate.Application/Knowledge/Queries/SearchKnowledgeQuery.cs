using EnterpriseMcpTemplate.Abstractions.AI;
using MediatR;

namespace EnterpriseMcpTemplate.Application.Knowledge.Queries;

public sealed record SearchKnowledgeQuery(
    string TenantId,
    string CollectionName,
    string Query,
    int TopK,
    string? EmbeddingProviderName,
    double? MaxDistance) : IRequest<RagSearchResult>;

public sealed class SearchKnowledgeQueryHandler : IRequestHandler<SearchKnowledgeQuery, RagSearchResult>
{
    private readonly IRagKnowledgeService _ragKnowledgeService;

    public SearchKnowledgeQueryHandler(IRagKnowledgeService ragKnowledgeService)
    {
        _ragKnowledgeService = ragKnowledgeService;
    }

    public Task<RagSearchResult> Handle(
        SearchKnowledgeQuery request,
        CancellationToken cancellationToken)
    {
        return _ragKnowledgeService.SearchAsync(
            new RagSearchRequest(
                request.TenantId,
                request.CollectionName,
                request.Query,
                request.TopK,
                request.EmbeddingProviderName,
                request.MaxDistance),
            cancellationToken);
    }
}
