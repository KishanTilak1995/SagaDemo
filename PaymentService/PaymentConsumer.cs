using MassTransit;
using SharedContracts;

namespace PaymentService
{
    public class PaymentConsumer:IConsumer<ProcessPayment>
    {
        public Task Consume(ConsumeContext<ProcessPayment> context)
        {
            Console.WriteLine($"💳 Processing payment for order {context.Message.OrderId}");
            return context.Publish(new PaymentCompleted(context.Message.OrderId));
        }
    }
}
