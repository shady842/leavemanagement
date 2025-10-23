using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace leavemanagement.Models
{
    public class SalesOrder
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string OrderNumber { get; set; } = string.Empty;

        public DateTime PlacedAt { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Draft;

        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        public int? RestaurantTableId { get; set; }
        public RestaurantTable? RestaurantTable { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Subtotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Tax { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Total { get; set; }

        public ICollection<SalesOrderItem> Items { get; set; } = new HashSet<SalesOrderItem>();

        public ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();
    }

    public class SalesOrderItem
    {
        public int Id { get; set; }

        public int SalesOrderId { get; set; }
        public SalesOrder? SalesOrder { get; set; }

        public int MenuItemId { get; set; }
        public MenuItem? MenuItem { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [NotMapped]
        public decimal LineTotal => Quantity * UnitPrice;
    }

    public class Payment
    {
        public int Id { get; set; }

        public int SalesOrderId { get; set; }
        public SalesOrder? SalesOrder { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public PaymentMethod Method { get; set; } = PaymentMethod.Cash;

        [MaxLength(100)]
        public string? Reference { get; set; }

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;
    }

    public class RestaurantTable
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public int Capacity { get; set; }

        public ICollection<SalesOrder> SalesOrders { get; set; } = new HashSet<SalesOrder>();
    }
}
