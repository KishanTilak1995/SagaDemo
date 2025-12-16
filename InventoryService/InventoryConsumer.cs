using MassTransit;
using SharedContracts;

namespace InventoryService
{
    public class InventoryConsumer:IConsumer<ReserveStock>
    {
        public Task Consume(ConsumeContext<ReserveStock> context)
        {
            Console.WriteLine($"📦 Reserving stock for order {context.Message.OrderId}");
            return context.Publish(new StockReserved(context.Message.OrderId));
        }
    }
}
