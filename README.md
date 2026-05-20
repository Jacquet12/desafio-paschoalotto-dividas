# desafio-paschoalotto-dividas

Solução full stack para consulta de dívidas por CPF, com valores atualizados (multa, juros e taxa administrativa), desenvolvida para o desafio técnico Paschoalotto.

## Objetivo do projeto

Permitir que o usuário autenticado informe um CPF, visualize dívidas agrupadas por produto em cards e acesse o detalhamento de encargos por parcela. Toda a regra financeira permanece no backend (.NET Domain); o frontend Angular apenas consome e exibe os dados da API.

## Tecnologias utilizadas

| Camada | Stack |
|--------|-------|
| Frontend | Angular 17, TypeScript, SCSS |
| Backend | .NET 9, Clean Architecture, DDD simplificado |
| Banco | PostgreSQL 16, EF Core Migrations |
| Seed | Excel oficial do desafio + CSV fallback |
| Cache | `IMemoryCache` via `ICacheService` (configurável, padrão 20 min) |
| Auth | JWT Bearer |
| Logs | Serilog + middleware com mascaramento de CPF |
| Testes | xUnit, FluentAssertions, Moq (Domain, Application, Infrastructure, **API controllers**) |
| Infra | Docker, Docker Compose, Nginx (SPA) |

## Arquitetura

O backend está organizado em quatro projetos principais:

- **Api** — HTTP, controllers, middleware, Swagger, DI
- **Application** — casos de uso, DTOs, validadores, `CacheOptions`
- **Domain** — entidades, value objects, `DebtCalculationService`
- **Infrastructure** — EF Core, repositórios, cache, JWT, importação CSV

Detalhes em [docs/architecture.md](docs/architecture.md).

## Estrutura de pastas

```text
desafio-paschoalotto-dividas/
├── backend/
│   ├── src/
│   │   ├── Paschoalotto.Debts.Api/
│   │   ├── Paschoalotto.Debts.Application/
│   │   ├── Paschoalotto.Debts.Domain/
│   │   └── Paschoalotto.Debts.Infrastructure/
│   └── tests/Paschoalotto.Debts.UnitTests/
├── frontend/                 # Angular 17
├── docs/
│   ├── architecture.md
│   ├── business-rules.md
│   ├── workflow.md           # Azure Logic Apps (proposta)
│   └── api-management.md     # Azure APIM (proposta)
├── docker-compose.yml
├── .env.example
└── README.md
```

## Fluxo da aplicação

1. Usuário acessa o frontend e faz login (`admin` / `admin123`).
2. Angular obtém JWT e armazena no `localStorage`.
3. Usuário informa CPF e dispara consulta.
4. Interceptor envia `Authorization: Bearer {token}`.
5. API valida JWT, normaliza CPF e consulta cache (`debts:{cpf}`).
6. Em cache miss, busca cliente/dívidas no PostgreSQL e aplica `DebtCalculationService`.
7. Resposta agrupada por produto é exibida em cards e detalhes.

No **desenvolvimento**, o Angular também registra chamadas HTTP no console (`http-logging.interceptor.ts`), com CPF mascarado na URL.

## Como rodar localmente

### 1. PostgreSQL

```bash
docker compose up postgres -d
```

Porta **5433** (host) → **5432** (container).

### 2. Backend

```bash
cd backend
dotnet restore
dotnet build
dotnet test
dotnet run --project src/Paschoalotto.Debts.Api
```

Connection string local: `Host=localhost;Port=5433` (ver `appsettings.json`).

Migrations e seed CSV rodam automaticamente no startup (Development).

### 3. Frontend

```bash
cd frontend
npm install
npm start
```

Acesse: http://localhost:4200

## Como rodar com Docker

```bash
docker compose down -v   # opcional: volume limpo
docker compose up --build
```

| Serviço | URL |
|---------|-----|
| Frontend | http://localhost:4200 |
| API / Swagger | http://localhost:8080/swagger |
| PostgreSQL (host) | localhost:5433 |

## Como executar testes

```bash
cd backend
dotnet test

cd ../frontend
npm run build
```

## Como acessar Swagger

Com a API em execução (local ou Docker):

http://localhost:8080/swagger

1. Execute `POST /api/v1/auth/login` com `{ "username": "admin", "password": "admin123" }`.
2. Copie o `accessToken`.
3. Clique em **Authorize** e informe: `Bearer {token}`.
4. Teste `GET /api/v1/debts/{cpf}`.

## Login e senha de teste

| Campo | Valor |
|-------|-------|
| Usuário | `admin` |
| Senha | `admin123` |

## CPF de teste

**Com seed Excel (padrão):**

| CPF | Cliente |
|-----|---------|
| `27915084658` | Antônio Brito |
| `91365287068` | Lorena Nunes |

**Com seed CSV (fallback):**

| CPF | Cliente |
|-----|---------|
| `20813456762` | Brayan Borges (3 parcelas) |
| `06312948560` | Srta. Maria Sophia Porto (5 parcelas) |
| `12345678901` | Sofia Sampaio |

Fluxo sugerido: login → consultar `27915084658` (Antônio Brito, Excel) → ver cards e detalhes.

Com seed via **CSV fallback**: `20813456762` (Brayan Borges).

## Regra de cálculo da dívida

Por parcela, na data de referência (hoje):

```text
Dias em atraso = max(0, hoje - vencimento)
Multa = 2% sobre valor original
Juros = 3% ao mês ÷ 30 × dias em atraso  (0 se não vencido)
Valor atualizado = original + multa + juros + taxa administrativa
```

Valores monetários arredondados para 2 casas (`MidpointRounding.AwayFromZero`).

Premissa documentada: o enunciado não especifica se os 3% de juros são ao dia ou ao mês. Adotamos **3% ao mês proporcional** (base 30 dias). Ver [docs/business-rules.md](docs/business-rules.md).

## EF Core Migrations

Schema em `backend/src/Paschoalotto.Debts.Infrastructure/Persistence/Migrations`.

```bash
cd backend
dotnet ef database update \
  --project src/Paschoalotto.Debts.Infrastructure \
  --startup-project src/Paschoalotto.Debts.Api
```

Criar nova migration:

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/Paschoalotto.Debts.Infrastructure \
  --startup-project src/Paschoalotto.Debts.Api \
  --output-dir Persistence/Migrations
```

Startup automático (`appsettings.json`):

```json
"DataSeed": {
  "SourceType": "Excel",
  "ExcelFilePath": "DataSeed/BASE CLIENTES_DIVIDAS.xlsx",
  "CsvFilePath": "DataSeed/clientes_dividas.csv"
},
"Database": {
  "ApplyMigrationsOnStartup": true,
  "SeedOnStartup": true
}
```

Em **Production** (`appsettings.Production.json`), migrations e seed automáticos ficam desligados.

## Fonte inicial de dados

O desafio Paschoalotto forneceu um arquivo **Excel** como fonte oficial. O projeto trata essa planilha como seed preferencial.

| Arquivo | Papel |
|---------|-------|
| `DataSeed/BASE CLIENTES_DIVIDAS.xlsx` | Fonte original do desafio (preferencial) |
| `DataSeed/clientes_dividas.csv` | Mesmos dados em texto, para versionamento e fallback |

**Fluxo no startup:**

1. Migrations EF Core criam o schema (`customers`, `debts`).
2. Se o banco **não** tiver clientes, o seed é executado.
3. Tenta importar do **Excel** configurado.
4. Se o Excel não existir, usa o **CSV** como fallback.
5. Não duplica clientes/dívidas em reinícios (idempotente por CPF + produto + parcela).

Colunas esperadas: `NOME`, `CPF`, `EMAIL`, `TELEFONE`, `PARCELA`, `VALOR_ORIGINAL`, `DATA_VENCIMENTO`, `TAXA_ADMINISTRATIVA` e opcionalmente `PRODUTO` (padrão: `Produto Financeiro`).

## Cache de 20 minutos

Configuração em `appsettings.json`:

```json
"Cache": {
  "DurationMinutes": 20
}
```

- Chave: `debts:{cpf}` (CPF normalizado, 11 dígitos)
- Implementação: `MemoryCacheService` (`IMemoryCache`)
- Duração lida via `IOptions<CacheOptions>` no `GetCustomerDebtsByCpfHandler`
- Padrão: 20 minutos se config ausente ou inválida
- Logs: cache hit, cache miss e cache set (CPF mascarado)

Variável de ambiente: `Cache__DurationMinutes=20`

## Logs e mascaramento de CPF

- **Serilog** — console e arquivo `logs/api-.log`
- **CorrelationIdMiddleware** — header `X-Correlation-Id`
- **RequestLoggingMiddleware** — método, path, status, tempo; CPF mascarado (`***.***.**-XX`)
- **Handler** — logs de cache hit/miss/set com CPF mascarado
- **Seed / migrations** — logs em `DatabaseInitializer`, importação Excel/CSV
- **Frontend (dev)** — `http-logging.interceptor.ts` no console do navegador

CPF completo **nunca** é registrado em log.

## JWT e segurança

| Item | Descrição |
|------|-----------|
| Login | `POST /api/v1/auth/login` |
| Consulta | `GET /api/v1/debts/{cpf}` — requer `[Authorize]` |
| Frontend | `AuthGuard`, interceptor Bearer, logout em 401 |
| CPF inválido | HTTP **400** com `ApiResponse` (`success: false`) |

**Desenvolvimento:** credenciais e secret em `appsettings.json` / `docker-compose.yml` são apenas para demo. Em produção, use variáveis de ambiente ou Azure Key Vault e troque o `Jwt:Secret`.

## Validação de CPF

Validação **estrutural** (Opção A — dados fictícios do CSV):

- Obrigatório
- Remove pontuação
- Exatamente 11 dígitos
- Rejeita sequências com todos os dígitos iguais (`00000000000`, etc.)

**Não** validamos dígitos verificadores oficiais, pois CPFs como `12345678901` são usados no seed de demonstração.

## GitFlow

| Branch | Uso |
|--------|-----|
| `main` | Versão estável para avaliação/entrega |
| `develop` | Integração contínua de desenvolvimento |
| `feature/*` | Uma branch por funcionalidade (ex.: `feature/jwt-auth`) |

Fluxo: `feature/*` → merge em `develop` → Pull Request → `main` quando estável.

## Diferenciais Azure

Logic Apps e APIM estão descritos como proposta de arquitetura, sem publicação em nuvem. O escopo desta entrega é execução local e via Docker; a API está preparada para exposição futura via APIM.

- [docs/workflow.md](docs/workflow.md) — proposta de orquestração com Azure Logic Apps
- [docs/api-management.md](docs/api-management.md) — proposta de exposição segura com Azure APIM (JWT, rate limit, versionamento)

Nenhum recurso Azure foi provisionado neste repositório por custo e foco do desafio.

## Melhorias futuras

- Validação completa de CPF com dígitos verificadores (e CPFs válidos no seed)
- Testes de integração (API + banco)
- Redis como cache distribuído em produção
- Externalização completa de secrets (Key Vault)
- Deploy real em Azure (Container Apps / App Service)
- APIM e Logic Apps publicados em assinatura Azure

## Endpoints

- `POST /api/v1/auth/login`
- `GET /api/v1/debts/{cpf}` (autenticado)

## Conexão PostgreSQL

| Ambiente | Connection string |
|----------|-------------------|
| API local | `Host=localhost;Port=5433;...` |
| Docker (backend → postgres) | `Host=postgres;Port=5432;...` |

## Variáveis de ambiente

Copie `.env.example` para `.env` e ajuste conforme necessário. Não commite secrets reais.

## Licença

Projeto de desafio técnico — uso educacional/avaliação.
