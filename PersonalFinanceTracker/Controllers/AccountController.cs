using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceTracker.Application.Features.Accounts.Commands.CreateAccount;

namespace PersonalFinanceTracker.UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class AccountController : ControllerBase
    {
        private readonly ISender _sender;

        public AccountController(ISender sender) => _sender = sender;

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] CreateAccountCommand command, CancellationToken ct)
        {
            var accountId = await _sender.Send(command, ct);
            return Created($"/api/account/{accountId}", new { id = accountId });
        }
    }
}
