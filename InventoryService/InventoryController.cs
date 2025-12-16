using MassTransit;
using Microsoft.AspNetCore.Mvc;
using SharedContracts;

namespace InventoryService
{
    [ApiController]
    [Route("api/inventory")]
    public class InventoryController:ControllerBase
    {
        private readonly IPublishEndpoint _publish;

        public InventoryController(IPublishEndpoint publish)
        {
            _publish = publish;
        }

        [HttpPost("failure")]
        public async Task<IActionResult> FailInventory([FromBody] OrderIdDto dto)
        {
            // Publish failure event to MassTransit
            await _publish.Publish(new InventoryFailed
            {
                OrderId = dto.OrderId
            });

            Console.WriteLine($"📢 Inventory failure published for OrderId: {dto.OrderId}");

            return Ok(new { message = $"Inventory failure published for OrderId: {dto.OrderId}" });
        }
    }
}
