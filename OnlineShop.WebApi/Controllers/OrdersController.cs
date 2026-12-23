using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Features.Orders.Commands.CreateOrder;
using OnlineShop.Application.Features.Orders.Queries.GetOrderById;

namespace OnlineShop.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public OrdersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById
            (Guid id, CancellationToken cancellationToken)
        {
            try
            {
                var order = await _mediator.Send(new GetOrderByIdQuery(id), cancellationToken);
                return Ok(order);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }


        }
        
        [HttpPost("{cartId:guid}")]
        public async Task<IActionResult> CreateOrder(Guid cartId , CancellationToken cancellationToken) 
        {
            try
            {
                var orderId = await _mediator.Send
                    (new CreateOrderCommand(cartId), cancellationToken);
                return Ok(orderId);

            }
            catch(KeyNotFoundException) 
            {
                return NotFound();
            }

        
        }
    }
}
