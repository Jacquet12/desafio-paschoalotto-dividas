# Arquitetura

Este projeto segue **Clean Architecture** com **DDD simplificado** no backend .NET 9.

## Camadas

| Projeto | Responsabilidade |
|---------|------------------|
| `Paschoalotto.Debts.Api` | Entrada HTTP, controllers, middleware, Swagger, JWT, Serilog |
| `Paschoalotto.Debts.Application` | Casos de uso, DTOs, validadores, interfaces de infraestrutura |
| `Paschoalotto.Debts.Domain` | Entidades, value objects, regras de cálculo, exceções de domínio |
| `Paschoalotto.Debts.Infrastructure` | EF Core, PostgreSQL, cache, JWT, importação Excel/CSV, repositórios |
| `Paschoalotto.Debts.UnitTests` | Testes unitários (xUnit, FluentAssertions, Moq) |

## Regra de dependência

```text
Api → Application → Domain
Api → Infrastructure → Application → Domain
```

- **Domain** não depende de Api, Application, Infrastructure nem EF Core.
- **Application** depende apenas de Domain.
- **Infrastructure** implementa interfaces definidas em Application (ex.: `ICustomerRepository`, `ICacheService`).
- **Api** orquestra a composição (DI) e expõe endpoints que delegam aos handlers.

## Fluxo de uma consulta por CPF

```text
Angular → GET /api/v1/debts/{cpf} (JWT)
    → DebtsController
    → GetCustomerDebtsByCpfHandler
        → CpfValidator
        → ICacheService (hit/miss)
        → ICustomerRepository
        → DebtCalculationService (Domain)
    → ApiResponse<CustomerDebtsResponse>
```

## DDD simplificado

- **Entities:** `Customer`, `Debt`
- **Value Objects:** `Cpf`, `Money`
- **Domain Service:** `DebtCalculationService`
- **Exceptions:** `DomainException`, `InvalidCpfException`

As entidades de domínio **não** são retornadas diretamente pela API. O repositório mapeia `CustomerEntity`/`DebtEntity` (Infrastructure) para entidades de domínio e o handler projeta DTOs de resposta.

## Frontend

Angular 17 consome a API e **não** implementa regras financeiras. Apenas formata e exibe os valores calculados no backend.
