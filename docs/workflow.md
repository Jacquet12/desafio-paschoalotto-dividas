# Fluxo com Azure Logic Apps (diferencial documentado)

Este fluxo é uma proposta de integração para o desafio técnico Paschoalotto. Não há Logic App publicada em Azure neste repositório; a solução roda localmente e via Docker. O documento descreve como a integração poderia ser feita em produção.

## Objetivo

Orquestrar a consulta de dívidas por CPF e integrar o resultado com outros sistemas corporativos (CRM, cobrança, notificações).

## Fluxo proposto

```text
[Cliente/Sistema externo]
        │
        ▼ HTTP POST (CPF)
[Azure Logic App - Trigger HTTP]
        │
        ├─ Valida payload (CPF presente)
        │
        ▼ HTTP GET + Bearer JWT
[Paschoalotto Debts API]
   GET /api/v1/debts/{cpf}
        │
        ├─ Sucesso (200)
        │     ├─ Registrar composição da dívida em sistema legado (ex.: SQL, Service Bus)
        │     └─ Opcional: enviar e-mail/Teams com resumo
        │
        └─ Erro (400/401/500)
              ├─ Registrar falha em log/Application Insights
              └─ Notificar equipe de operações
```

## Passos detalhados

1. **Trigger HTTP** — Logic App recebe `{ "cpf": "20813456762" }`.
2. **Obter token** — chamada a `POST /api/v1/auth/login` (ou uso de token pré-gerado via Key Vault).
3. **Consultar dívidas** — `GET /api/v1/debts/{cpf}` com header `Authorization: Bearer {token}`.
4. **Tratar resposta** — JSON com `customerName`, `debts[]`, totais e parcelas.
5. **Pós-processamento** — gravar em banco auxiliar, fila ou planilha conforme regra de negócio externa.
6. **Erro** — em 400 (CPF inválido) ou 401 (token expirado), ramo de tratamento com alerta.

## Benefícios

- Desacoplamento entre canais de entrada e a API de cálculo.
- Orquestração visual e manutenção sem redeploy da API.
- Integração nativa com conectores Azure (Office 365, SQL, HTTP, etc.).

## Limitações desta entrega

- Implementação local/Docker apenas.
- Logic App não provisionado (custo e escopo do desafio).
