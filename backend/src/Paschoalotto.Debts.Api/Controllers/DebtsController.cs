using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Paschoalotto.Debts.Application.Interfaces;
using Paschoalotto.Debts.Application.UseCases.GetCustomerDebtsByCpf;

namespace Paschoalotto.Debts.Api.Controllers;

[ApiController]
[Route("api/v1/debts")]
[Authorize]
public class DebtsController : ControllerBase
{
    private readonly IGetCustomerDebtsByCpfHandler _handler;

    public DebtsController(IGetCustomerDebtsByCpfHandler handler) => _handler = handler;

    [HttpGet("{cpf}")]
    public async Task<IActionResult> GetByCpf(string cpf, CancellationToken cancellationToken)
    {
        var result = await _handler.HandleAsync(new GetCustomerDebtsByCpfQuery(cpf), cancellationToken);

        if (result.IsInvalidCpf)
            return BadRequest(result.Response);

        return Ok(result.Response);
    }
}
