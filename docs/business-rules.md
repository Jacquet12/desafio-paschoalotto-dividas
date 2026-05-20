# Regras de negócio

## Consulta por CPF

1. CPF obrigatório, normalizado para 11 dígitos.
2. Validação estrutural: 11 dígitos, não aceita todos os dígitos iguais. Dígitos verificadores **não** são validados (CPFs fictícios no seed).
3. CPF inválido → HTTP 400 com `ApiResponse` (`success: false`).
4. Cache por chave `debts:{cpf}` — duração configurável em `Cache:DurationMinutes` (padrão 20).
5. Cliente inexistente ou sem dívidas → HTTP 200 com lista vazia e mensagem amigável.

## Cálculo do valor atualizado (por parcela)

```text
DaysOverdue = max(0, hoje - vencimento)
FineAmount = OriginalAmount × 2%
InterestAmount = OriginalAmount × 3% ÷ 30 × DaysOverdue
UpdatedAmount = OriginalAmount + FineAmount + InterestAmount + AdministrativeFee
```

### Premissa documentada

O enunciado cita **3% de juros considerando os dias de atraso**, sem especificar se é ao dia ou ao mês. Adotamos **3% ao mês**, proporcional por dia (base 30 dias).

## Agrupamento na resposta

- Cards por `productName`
- `totalUpdatedAmount` = soma dos `updatedAmount` das parcelas do produto
