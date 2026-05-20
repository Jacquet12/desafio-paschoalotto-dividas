# Azure API Management (APIM) — diferencial documentado

Este documento descreve uma proposta de exposição da API via Azure API Management, não uma implementação em nuvem. O projeto foi preparado para execução local e via Docker; o conteúdo abaixo indica como a mesma API poderia ser publicada com APIM em produção.

## Cenário

Expor `GET /api/v1/debts/{cpf}` e `POST /api/v1/auth/login` para parceiros internos/externos com governança centralizada.

## Arquitetura sugerida

```text
[Cliente] → [Azure APIM] → [Backend .NET / Container Apps / App Service]
                ↓
         [Application Insights]
```

## Políticas recomendadas

### Validação JWT

- APIM valida o token antes de encaminhar ao backend (`validate-jwt`).
- Issuer e audience alinhados a `Jwt:Issuer` e `Jwt:Audience`.
- Reduz carga de autenticação no backend e bloqueia tokens inválidos na borda.

### Rate limiting

- Limite por subscription key ou IP (ex.: 100 req/min por cliente).
- Proteção contra abuso na consulta por CPF.

### Versionamento

- URL path: `/debts/v1/debts/{cpf}` ou header `api-version`.
- Permite evoluir contratos sem quebrar consumidores legados.

### Logging e correlação

- Política `set-header` para `X-Correlation-Id` (alinhado ao middleware da API).
- Envio de telemetria para Application Insights.

### Transformação de headers

- Inserir `X-Forwarded-For`, remover headers sensíveis do cliente.
- Opcional: injetar claims do JWT em headers internos para auditoria.

### Proteção do backend

- Backend em rede privada (VNet integration); APIM como único ponto público.
- Whitelist de IPs para ambientes restritos.

## Endpoint principal

| Método | Rota exposta | Backend |
|--------|--------------|---------|
| POST | `/api/v1/auth/login` | Autenticação JWT |
| GET | `/api/v1/debts/{cpf}` | Consulta de dívidas (autenticado) |

## Benefícios

- Segurança e throttling na borda.
- Documentação OpenAPI centralizada no Developer Portal.
- Métricas unificadas de consumo por API key.

## Limitações desta entrega

- Swagger local em `http://localhost:8080/swagger` (Development).
- Sem recurso APIM provisionado no Azure.
