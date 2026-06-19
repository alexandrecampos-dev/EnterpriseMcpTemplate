# EnterpriseMcpTemplate

Template corporativo para servidores MCP em .NET com:

- host MCP oficial baseado em tools
- host HTTP para administração e observabilidade
- RAG com PostgreSQL + `pgvector`
- multi-provider para chat e embeddings
- guardrails para prompt, tools e contexto
- integração futura com Claude Console Skills

## Solução

- [EnterpriseMcpTemplate.slnx](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/EnterpriseMcpTemplate.slnx)

## Estrutura

- [src/EnterpriseMcpTemplate.Abstractions](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Abstractions)
- [src/EnterpriseMcpTemplate.Domain](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Domain)
- [src/EnterpriseMcpTemplate.Application](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Application)
- [src/EnterpriseMcpTemplate.Infrastructure](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Infrastructure)
- [src/EnterpriseMcpTemplate.Host.Mcp](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Host.Mcp)
- [src/EnterpriseMcpTemplate.Host.Api](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Host.Api)
- [src/EnterpriseMcpTemplate.Workers.Embedding](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/src/EnterpriseMcpTemplate.Workers.Embedding)
- [tests/EnterpriseMcpTemplate.Tests](/C:/Laboratorio/LibraryMCP/EnterpriseMcpTemplate/tests/EnterpriseMcpTemplate.Tests)

## Capacidades atuais

- MCP oficial com `AddMcpServer()`, `WithStdioServerTransport()` e tools por assembly
- providers nativos `azure-openai` e `openai-compatible`
- Claude Console isolado pela fronteira de skills
- ingestão textual RAG com chunking, embeddings e persistência vetorial
- busca vetorial por `CosineDistance`
- worker de backfill de embeddings
- endpoints HTTP para blueprint, tools, chat e RAG

## Tools MCP expostas

- `system_blueprint`
- `system_providers`
- `guardrails_validate`
- `ai_chat_complete`
- `rag_register_document`
- `rag_search`
- `skills_claude_list`

## Próximos passos recomendados

1. Renomear a pasta raiz para o nome definitivo da arquitetura.
2. Inicializar um repositório Git novo para o template limpo.
3. Adicionar migrations e bootstrap de banco.
4. Evoluir auditoria persistente e autenticação corporativa.
