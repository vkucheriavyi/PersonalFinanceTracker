using MediatR;
using Microsoft.AspNetCore.Mvc;
using PersonalFinanceTracker.Application.Features.Categories.CreateCategory;

namespace PersonalFinanceTracker.UI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public sealed class CategoryController : ControllerBase
    {
        private readonly ISender _sender;

        public CategoryController(ISender sender)
        {
            _sender = sender;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCategoryCommand command, CancellationToken ct)
        {
            var createdId = await _sender.Send(command, ct);
            return Created($"api/category/{createdId}", new { id = createdId });
        }
    }
}
