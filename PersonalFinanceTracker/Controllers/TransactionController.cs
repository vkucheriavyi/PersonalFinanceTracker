using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceTracker.Application.Features.Transactions.CreateTransaction;

namespace PersonalFinanceTracker.UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class TransactionController : ControllerBase
    {
        private readonly ISender _sender;

        public TransactionController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTransactionCommand command, CancellationToken ct)
        {
            var createdId = await _sender.Send(command, ct);
            return Created($"/api/transaction/{createdId}", new { id = createdId});
        }
    }
}
