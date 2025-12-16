using MassTransit;
using SharedContracts;

namespace OrderService
{
    public class OrderStateMachine:MassTransitStateMachine<OrderState>
    {
        public OrderStateMachine()
        {
            InstanceState(x => x.CurrentState);

            // Define events and correlate by OrderId
            Event(() => OrderCreatedEvent, x => x.CorrelateById(m => m.Message.OrderId));
            Event(() => PaymentFailedEvent, x => x.CorrelateById(m => m.Message.OrderId));
            Event(() => InventoryFailedEvent, x => x.CorrelateById(m => m.Message.OrderId));

            // Saga workflow
            Initially(
                When(OrderCreatedEvent)
                    .Then(ctx =>
                    {
                        ctx.Instance.OrderId = ctx.Data.OrderId;
                        Console.WriteLine($"📦 Order created: {ctx.Data.OrderId}");
                    })
                    .TransitionTo(Created)
            );

            DuringAny(
                When(PaymentFailedEvent)
                    .Then(ctx => Console.WriteLine($"❌ Payment failed for Order {ctx.Data.OrderId}"))
                    .Publish(ctx => new CancelOrder(ctx.Data.OrderId))
                    .Finalize(),

                When(InventoryFailedEvent)
                    .Then(ctx => Console.WriteLine($"❌ Inventory failed for Order {ctx.Data.OrderId}"))
                    .Publish(ctx => new CancelOrder(ctx.Data.OrderId))
                    .Finalize()
            );

            // States
            State(() => Created);
        }

        // States
        public State Created { get; private set; }

        // Events
        public Event<OrderCreated> OrderCreatedEvent { get; private set; }
        public Event<PaymentFailed> PaymentFailedEvent { get; private set; }
        public Event<InventoryFailed> InventoryFailedEvent { get; private set; }
    }
}   
