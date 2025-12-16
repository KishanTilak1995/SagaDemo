using MassTransit;
using Microsoft.AspNetCore.Mvc;
using SharedContracts;

namespace OrderService
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController:ControllerBase
    {
        private readonly IPublishEndpoint _publish;

        public OrdersController(IPublishEndpoint publish)
        {
            _publish = publish;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder()
        {
            var orderId = Guid.NewGuid();
            Console.WriteLine($"📦 Creating Order {orderId}");

            // Publish OrderCreated event to start the saga
            await _publish.Publish(new OrderCreated(orderId));

            return Ok(new { OrderId = orderId, Message = "Order Created and Saga Triggered" });
        }
    }
}
