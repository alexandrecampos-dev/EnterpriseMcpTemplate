using EnterpriseMcpTemplate.Abstractions.AI;
using MediatR;

namespace EnterpriseMcpTemplate.Application.Knowledge.Commands;

public sealed record RegisterTextDocumentCommand(
    string TenantId,
    string CollectionName,
    string Title,
    string SourceUri,
    string Content,
    string ContentType,
    string? EmbeddingProviderName) : IRequest<RagDocumentRegistrationResult>;

public sealed class RegisterTextDocumentCommandHandler : IRequestHandler<RegisterTextDocumentCommand, RagDocumentRegistrationResult>
{
    private readonly IRagKnowledgeService _ragKnowledgeService;

    public RegisterTextDocumentCommandHandler(IRagKnowledgeService ragKnowledgeService)
    {
        _ragKnowledgeService = ragKnowledgeService;
    }

    public Task<RagDocumentRegistrationResult> Handle(
        RegisterTextDocumentCommand request,
        CancellationToken cancellationToken)
    {
        return _ragKnowledgeService.RegisterTextDocumentAsync(
            new RagDocumentRegistrationRequest(
                request.TenantId,
                request.CollectionName,
                request.Title,
                request.SourceUri,
                request.Content,
                request.ContentType,
                request.EmbeddingProviderName),
            cancellationToken);
    }
}
