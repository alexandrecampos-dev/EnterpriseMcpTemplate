# EnterpriseMcpTemplate

Base corporativa para criar servidores MCP em .NET com:

- `Host.Mcp` dedicado para transporte MCP oficial
- `Host.Api` para admin, health e observabilidade
- `Workers.Embedding` para pipelines assíncronos
- `Application` para casos de uso e catálogo de tools
- `Domain` limpo, sem acoplamento a fornecedor ou `pgvector`
- `Infrastructure` para EF Core, PostgreSQL, `pgvector`, options e adapters
- `Abstractions` para contratos compartilhados

## Solução

- [EnterpriseMcpTemplate.slnx](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/EnterpriseMcpTemplate.slnx)

## Projetos

- [EnterpriseMcpTemplate.Abstractions](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Abstractions)
- [EnterpriseMcpTemplate.Domain](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Domain)
- [EnterpriseMcpTemplate.Application](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Application)
- [EnterpriseMcpTemplate.Infrastructure](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Infrastructure)
- [EnterpriseMcpTemplate.Host.Mcp](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Host.Mcp)
- [EnterpriseMcpTemplate.Host.Api](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Host.Api)
- [EnterpriseMcpTemplate.Workers.Embedding](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Workers.Embedding)
- [EnterpriseMcpTemplate.Tests](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/tests/EnterpriseMcpTemplate.Tests)

## Direção arquitetural

- `ModelContextProtocol` no host MCP
- `Microsoft.Extensions.AI` como base para multi-LLM
- `PostgreSQL + pgvector` para recuperação vetorial
- providers nativos `azure-openai` e `openai-compatible`
- Claude Console mantido pela fronteira de `skills`
- guardrails para prompt, tool e contexto
- auditoria e rate limiting desde o esqueleto

## MCP oficial já ligado

O projeto [EnterpriseMcpTemplate.Host.Mcp](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Host.Mcp) já usa:

- `AddMcpServer()`
- `WithStdioServerTransport()`
- `WithToolsFromAssembly()`

Tools iniciais expostas pelo host MCP:

- `system_blueprint`
- `system_providers`
- `guardrails_validate`
- `ai_chat_complete`
- `rag_register_document`
- `rag_search`
- `skills_claude_list`

## Fluxos já prontos

1. Registro keyed de providers de chat e embedding por configuração.
2. Serviço de chat protegido por guardrails.
3. Ingestão textual com chunking, embeddings e persistência vetorial.
4. Busca semântica com `CosineDistance` sobre `pgvector`.
5. Worker de backfill para embeddings pendentes.
6. Endpoints HTTP de blueprint, catálogo de tools, chat e RAG.

## Próximos blocos

1. Adicionar migrations EF Core e bootstrap opcional do banco.
2. Evoluir auditoria para trilha persistente por tool/request.
3. Integrar execução real de Claude Console Skills além do catálogo.
4. Adicionar autenticação/autorização corporativa nos hosts HTTP e MCP.
