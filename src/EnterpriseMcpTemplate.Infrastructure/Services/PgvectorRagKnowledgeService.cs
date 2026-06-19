using System.Security.Cryptography;
using System.Text;
using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Domain.Knowledge;
using EnterpriseMcpTemplate.Infrastructure.Options;
using EnterpriseMcpTemplate.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Pgvector;
using Pgvector.EntityFrameworkCore;

namespace EnterpriseMcpTemplate.Infrastructure.Services;

public sealed class PgvectorRagKnowledgeService : IRagKnowledgeService
{
    private readonly KnowledgeDbContext _dbContext;
    private readonly ITextEmbeddingService _embeddingService;
    private readonly ProviderOptionsResolver _providerResolver;
    private readonly IOptions<RagOptions> _ragOptions;
    private readonly ILogger<PgvectorRagKnowledgeService> _logger;

    public PgvectorRagKnowledgeService(
        KnowledgeDbContext dbContext,
        ITextEmbeddingService embeddingService,
        ProviderOptionsResolver providerResolver,
        IOptions<RagOptions> ragOptions,
        ILogger<PgvectorRagKnowledgeService> logger)
    {
        _dbContext = dbContext;
        _embeddingService = embeddingService;
        _providerResolver = providerResolver;
        _ragOptions = ragOptions;
        _logger = logger;
    }

    public async Task<RagDocumentRegistrationResult> RegisterTextDocumentAsync(
        RagDocumentRegistrationRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateDocumentRequest(request);

        var checksum = ComputeChecksum(request.Content);
        var embeddingProviderName = request.EmbeddingProviderName ?? _providerResolver.ResolveEmbedding().Name;
        var collection = await GetOrCreateCollectionAsync(
            request.TenantId,
            request.CollectionName,
            embeddingProviderName,
            cancellationToken);

        var existingDocument = await _dbContext.Documents
            .AsNoTracking()
            .Where(item => item.CollectionId == collection.Id && item.Checksum == checksum)
            .Select(item => new { item.Id })
            .FirstOrDefaultAsync(cancellationToken);

        if (existingDocument is not null)
        {
            return new RagDocumentRegistrationResult(
                collection.Id,
                existingDocument.Id,
                0,
                embeddingProviderName,
                "already-indexed");
        }

        var document = new KnowledgeDocument(
            collection.Id,
            request.Title,
            request.SourceUri,
            request.ContentType,
            checksum,
            "indexed");

        var chunks = ChunkContent(request.Content)
            .Select((content, index) => new KnowledgeChunk(
                document.Id,
                index,
                content,
                EstimateTokens(content),
                $"chunk-{index + 1}"))
            .ToArray();

        foreach (var chunk in chunks)
        {
            document.AddChunk(chunk);
        }

        _dbContext.Documents.Add(document);
        _dbContext.Chunks.AddRange(chunks);

        foreach (var chunk in chunks)
        {
            var embedding = await _embeddingService.GenerateAsync(
                chunk.Content,
                embeddingProviderName,
                cancellationToken);

            _dbContext.Embeddings.Add(new ChunkEmbeddingRecord
            {
                ChunkId = chunk.Id,
                ProviderName = embedding.ProviderName,
                ModelName = embedding.Model,
                CreatedAtUtc = DateTime.UtcNow,
                Embedding = new Vector(embedding.Values.ToArray())
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "Documento indexado na colecao {CollectionName} para tenant {TenantId}. DocumentId={DocumentId}, Chunks={ChunkCount}",
            request.CollectionName,
            request.TenantId,
            document.Id,
            chunks.Length);

        return new RagDocumentRegistrationResult(
            collection.Id,
            document.Id,
            chunks.Length,
            embeddingProviderName,
            "indexed");
    }

    public async Task<RagSearchResult> SearchAsync(
        RagSearchRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateSearchRequest(request);

        var collection = await _dbContext.Collections
            .AsNoTracking()
            .FirstOrDefaultAsync(item =>
                item.OwnerTenantId == request.TenantId &&
                item.Name == request.CollectionName,
                cancellationToken);

        if (collection is null)
        {
            return new RagSearchResult(
                request.Query,
                request.EmbeddingProviderName ?? _providerResolver.ResolveEmbedding().Name,
                []);
        }

        var embeddingProviderName = !string.IsNullOrWhiteSpace(request.EmbeddingProviderName)
            ? request.EmbeddingProviderName
            : !string.IsNullOrWhiteSpace(collection.EmbeddingProfile)
                ? collection.EmbeddingProfile
                : _providerResolver.ResolveEmbedding().Name;
        var queryEmbedding = await _embeddingService.GenerateAsync(
            request.Query,
            embeddingProviderName,
            cancellationToken);
        var vector = new Vector(queryEmbedding.Values.ToArray());
        var topK = request.TopK > 0 ? request.TopK : _ragOptions.Value.DefaultTopK;

        var query = from embedding in _dbContext.Embeddings.AsNoTracking()
                    join chunk in _dbContext.Chunks.AsNoTracking() on embedding.ChunkId equals chunk.Id
                    join document in _dbContext.Documents.AsNoTracking() on chunk.DocumentId equals document.Id
                    where document.CollectionId == collection.Id && embedding.Embedding != null
                    select new
                    {
                        chunk.Id,
                        chunk.DocumentId,
                        document.Title,
                        document.SourceUri,
                        chunk.Content,
                        chunk.SourceReference,
                        Distance = embedding.Embedding!.CosineDistance(vector)
                    };

        if (request.MaxDistance is not null)
        {
            query = query.Where(item => item.Distance <= request.MaxDistance.Value);
        }

        var hits = await query
            .OrderBy(item => item.Distance)
            .Take(topK)
            .Select(item => new RagSearchHit(
                item.Id,
                item.DocumentId,
                item.Title,
                item.SourceUri,
                item.Content,
                item.SourceReference,
                item.Distance))
            .ToArrayAsync(cancellationToken);

        return new RagSearchResult(request.Query, queryEmbedding.ProviderName, hits);
    }

    public async Task<int> BackfillEmbeddingsAsync(
        int batchSize,
        CancellationToken cancellationToken = default)
    {
        var effectiveBatchSize = batchSize > 0 ? batchSize : _ragOptions.Value.BackfillBatchSize;
        var pendingChunks = await (
                from chunk in _dbContext.Chunks
                join document in _dbContext.Documents on chunk.DocumentId equals document.Id
                join collection in _dbContext.Collections on document.CollectionId equals collection.Id
                join embedding in _dbContext.Embeddings on chunk.Id equals embedding.ChunkId into chunkEmbeddings
                from embedding in chunkEmbeddings.DefaultIfEmpty()
                where embedding == null
                orderby chunk.CreatedAtUtc
                select new
                {
                    Chunk = chunk,
                    collection.EmbeddingProfile
                })
            .Take(effectiveBatchSize)
            .ToArrayAsync(cancellationToken);

        foreach (var pending in pendingChunks)
        {
            var embedding = await _embeddingService.GenerateAsync(
                pending.Chunk.Content,
                pending.EmbeddingProfile,
                cancellationToken);

            _dbContext.Embeddings.Add(new ChunkEmbeddingRecord
            {
                ChunkId = pending.Chunk.Id,
                ProviderName = embedding.ProviderName,
                ModelName = embedding.Model,
                CreatedAtUtc = DateTime.UtcNow,
                Embedding = new Vector(embedding.Values.ToArray())
            });
        }

        if (pendingChunks.Length > 0)
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return pendingChunks.Length;
    }

    private async Task<KnowledgeCollection> GetOrCreateCollectionAsync(
        string tenantId,
        string collectionName,
        string embeddingProviderName,
        CancellationToken cancellationToken)
    {
        var collection = await _dbContext.Collections
            .FirstOrDefaultAsync(
                item => item.OwnerTenantId == tenantId && item.Name == collectionName,
                cancellationToken);

        if (collection is not null)
        {
            return collection;
        }

        collection = new KnowledgeCollection(
            collectionName,
            tenantId,
            embeddingProviderName);

        _dbContext.Collections.Add(collection);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return collection;
    }

    private IReadOnlyCollection<string> ChunkContent(string content)
    {
        var words = content
            .Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (words.Length == 0)
        {
            return [string.Empty];
        }

        var chunkSize = Math.Max(32, _ragOptions.Value.ChunkSizeWords);
        var overlap = Math.Max(0, Math.Min(_ragOptions.Value.ChunkOverlapWords, chunkSize / 2));
        var step = Math.Max(1, chunkSize - overlap);
        var chunks = new List<string>();

        for (var index = 0; index < words.Length; index += step)
        {
            var currentWords = words.Skip(index).Take(chunkSize).ToArray();
            if (currentWords.Length == 0)
            {
                break;
            }

            chunks.Add(string.Join(' ', currentWords));

            if (index + currentWords.Length >= words.Length)
            {
                break;
            }
        }

        return chunks;
    }

    private static string ComputeChecksum(string content)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(content));
        return Convert.ToHexString(bytes);
    }

    private static int EstimateTokens(string content)
        => Math.Max(1, content.Length / 4);

    private static void ValidateDocumentRequest(RagDocumentRegistrationRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TenantId))
        {
            throw new ArgumentException("TenantId é obrigatório.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.CollectionName))
        {
            throw new ArgumentException("CollectionName é obrigatório.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            throw new ArgumentException("Title é obrigatório.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Content))
        {
            throw new ArgumentException("Content é obrigatório.", nameof(request));
        }
    }

    private static void ValidateSearchRequest(RagSearchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.TenantId))
        {
            throw new ArgumentException("TenantId é obrigatório.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.CollectionName))
        {
            throw new ArgumentException("CollectionName é obrigatório.", nameof(request));
        }

        if (string.IsNullOrWhiteSpace(request.Query))
        {
            throw new ArgumentException("Query é obrigatória.", nameof(request));
        }
    }
}
