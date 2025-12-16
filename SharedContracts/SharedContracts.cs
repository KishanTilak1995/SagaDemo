using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharedContracts
{
    public record OrderCreated(Guid OrderId);
    public record ProcessPayment(Guid OrderId);
    public record PaymentCompleted(Guid OrderId);
    public record ReserveStock(Guid OrderId);
    public record StockReserved(Guid OrderId);
    public record CancelOrder(Guid OrderId);

    public record OrderIdDto
    {
        public Guid OrderId { get; set; }
    }

    public record PaymentFailed
    {
        public Guid OrderId { get; set; }
    }

    public record InventoryFailed
    {
        public Guid OrderId { get; set; }
    }
}
