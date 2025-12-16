using MassTransit;
using Microsoft.AspNetCore.Mvc;
using SharedContracts;

namespace PaymentService
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController:ControllerBase
    {
        private readonly IPublishEndpoint _publish;

        public PaymentController(IPublishEndpoint publish)
        {
            _publish = publish;
        }

        [HttpPost("failure")]
        public async Task<IActionResult> FailPayment([FromBody] OrderIdDto dto)
        {
            // Publish failure event to MassTransit
            await _publish.Publish(new PaymentFailed
            {
                OrderId = dto.OrderId
            });

            Console.WriteLine($"📢 Payment failure published for OrderId: {dto.OrderId}");

            return Ok(new { message = $"Payment failure published for OrderId: {dto.OrderId}" });
        }
    }
}
