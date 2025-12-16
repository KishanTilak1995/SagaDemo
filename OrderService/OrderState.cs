using MassTransit;

namespace OrderService
{
    public class OrderState:SagaStateMachineInstance
    {
        // Required by MassTransit to identify saga instances
        public Guid CorrelationId { get; set; }

        // Current state string used by the state machine
        public string CurrentState { get; set; } = string.Empty;

        // Additional properties for your saga
        public Guid OrderId { get; set; }
    }
}
