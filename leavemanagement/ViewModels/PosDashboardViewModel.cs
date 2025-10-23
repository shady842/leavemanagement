namespace leavemanagement.ViewModels
{
    public class PosDashboardViewModel
    {
        public decimal TodaySales { get; set; }
        public int OpenOrders { get; set; }
        public int PendingPurchaseOrders { get; set; }
        public decimal InventoryValue { get; set; }

        public IList<InventorySnapshot> LowStockItems { get; set; } = new List<InventorySnapshot>();
        public IList<OrderSummary> RecentOrders { get; set; } = new List<OrderSummary>();
        public IList<JournalSummary> RecentJournalEntries { get; set; } = new List<JournalSummary>();

        public class InventorySnapshot
        {
            public string Name { get; set; } = string.Empty;
            public string Unit { get; set; } = string.Empty;
            public decimal QuantityOnHand { get; set; }
            public decimal ReorderLevel { get; set; }
        }

        public class OrderSummary
        {
            public string OrderNumber { get; set; } = string.Empty;
            public DateTime PlacedAt { get; set; }
            public decimal Total { get; set; }
            public string Status { get; set; } = string.Empty;
        }

        public class JournalSummary
        {
            public DateTime EntryDate { get; set; }
            public string Reference { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal TotalDebit { get; set; }
            public decimal TotalCredit { get; set; }
        }
    }
}
