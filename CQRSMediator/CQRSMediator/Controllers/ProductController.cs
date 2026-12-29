using CQRSMediator.CQRS.Commands;
using CQRSMediator.CQRS.Queries;
using CQRSMediator.Notifications;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CQRSMediator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IMediator mediator;
        public ProductController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductCommand command, CancellationToken cancellationToken)
        {
            return Ok(await mediator.Send(command, cancellationToken));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await mediator.Send(new GetAllProductQuery(), cancellationToken));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
        {
            //return Ok(await mediator.Send(new GetProductByIdQuery { Id = id }));

            var product = await mediator.Send(new GetProductByIdQuery { Id = id }, cancellationToken);
            return product is null ? NotFound() : Ok(product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateProductCommand command, CancellationToken cancellationToken)
        {
            //command.Id = id;
            //return Ok(await mediator.Send(command));

            command.Id = id;
            var result = await mediator.Send(command, cancellationToken);
            return result == 0 ? NotFound() : Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            //return Ok(await mediator.Send(new DeleteProductByIdCommand { Id = id }));

            var result = await mediator.Send(new DeleteProductByIdCommand { Id = id }, cancellationToken);
            if (result == 0) return NotFound();
            await mediator.Publish(new DeleteProductNotification { ProductId = id }, cancellationToken);
            return Ok(result);
        }
    }
}
