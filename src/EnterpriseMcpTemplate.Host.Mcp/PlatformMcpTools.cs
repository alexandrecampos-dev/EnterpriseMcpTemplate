using System.ComponentModel;
using EnterpriseMcpTemplate.Abstractions.AI;
using EnterpriseMcpTemplate.Abstractions.Skills;
using ModelContextProtocol.Server;

namespace EnterpriseMcpTemplate.Host.Mcp;

[McpServerToolType]
public sealed class PlatformMcpTools
{
    private readonly IRagBlueprintService _blueprintService;
    private readonly IProviderRegistry _providerRegistry;
    private readonly IGuardrailPipeline _guardrailPipeline;
    private readonly IRagKnowledgeService _ragKnowledgeService;
    private readonly IClaudeSkillGateway _claudeSkillGateway;
    private readonly IChatCompletionService _chatCompletionService;

    public PlatformMcpTools(
        IRagBlueprintService blueprintService,
        IProviderRegistry providerRegistry,
        IGuardrailPipeline guardrailPipeline,
        IRagKnowledgeService ragKnowledgeService,
        IClaudeSkillGateway claudeSkillGateway,
        IChatCompletionService chatCompletionService)
    {
        _blueprintService = blueprintService;
        _providerRegistry = providerRegistry;
        _guardrailPipeline = guardrailPipeline;
        _ragKnowledgeService = ragKnowledgeService;
        _claudeSkillGateway = claudeSkillGateway;
        _chatCompletionService = chatCompletionService;
    }

    [McpServerTool, Description("Descreve o blueprint arquitetural do template MCP corporativo.")]
    public Task<object> system_blueprint()
    {
        return _blueprintService.DescribeAsync();
    }

    [McpServerTool, Description("Lista os providers de chat e embedding registrados para a plataforma.")]
    public Task<IReadOnlyCollection<LlmProviderDescriptor>> system_providers()
    {
        return _providerRegistry.ListAsync();
    }

    [McpServerTool, Description("Avalia prompt, tools e contexto com o pipeline de guardrails configurado.")]
    public Task<GuardrailEvaluationResult> guardrails_validate(
        [Description("Prompt a ser avaliado pelo pipeline de guardrails.")] string prompt,
        [Description("Tools solicitadas pelo fluxo atual.")] string[] requestedTools,
        [Description("Trechos de contexto recuperado que serão enviados ao modelo.")] string[] contextSnippets)
    {
        return _guardrailPipeline.EvaluateAsync(
            new GuardrailRequest(prompt, requestedTools, contextSnippets));
    }

    [McpServerTool, Description("Executa chat protegido por guardrails usando o provider configurado.")]
    public Task<ChatCompletionResult> ai_chat_complete(
        [Description("Prompt principal do usuário.")] string prompt,
        [Description("Instrução de sistema opcional.")] string? systemPrompt = null,
        [Description("Provider de chat específico.")] string? providerName = null)
    {
        return _chatCompletionService.CompleteAsync(
            new ChatCompletionRequest(prompt, systemPrompt, [], [], providerName));
    }

    [McpServerTool, Description("Indexa um documento textual em uma coleção RAG com pgvector.")]
    public Task<RagDocumentRegistrationResult> rag_register_document(
        [Description("Identificador do tenant.")] string tenantId,
        [Description("Nome lógico da coleção.")] string collectionName,
        [Description("Título do documento.")] string title,
        [Description("Origem lógica do documento.")] string sourceUri,
        [Description("Conteúdo textual bruto do documento.")] string content,
        [Description("Tipo do conteúdo.")] string contentType = "text/plain",
        [Description("Provider de embedding específico.")] string? embeddingProviderName = null)
    {
        return _ragKnowledgeService.RegisterTextDocumentAsync(
            new RagDocumentRegistrationRequest(
                tenantId,
                collectionName,
                title,
                sourceUri,
                content,
                contentType,
                embeddingProviderName));
    }

    [McpServerTool, Description("Executa busca vetorial em uma coleção RAG corporativa.")]
    public Task<RagSearchResult> rag_search(
        [Description("Identificador do tenant.")] string tenantId,
        [Description("Nome lógico da coleção.")] string collectionName,
        [Description("Consulta semântica.")] string query,
        [Description("Quantidade máxima de chunks retornados.")] int topK = 5,
        [Description("Provider de embedding específico.")] string? embeddingProviderName = null,
        [Description("Filtro opcional por distância máxima.")] double? maxDistance = null)
    {
        return _ragKnowledgeService.SearchAsync(
            new RagSearchRequest(
                tenantId,
                collectionName,
                query,
                topK,
                embeddingProviderName,
                maxDistance));
    }

    [McpServerTool, Description("Lista as skills mapeadas para integração futura com Claude Console.")]
    public Task<IReadOnlyCollection<ClaudeSkillDescriptor>> skills_claude_list()
    {
        return _claudeSkillGateway.ListAsync();
    }
}
