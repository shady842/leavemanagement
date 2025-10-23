namespace leavemanagement.ViewModels
{
    public class PurchaseOrderListViewModel
    {
        public IList<PurchaseOrderSummary> Orders { get; set; } = new List<PurchaseOrderSummary>();

        public class PurchaseOrderSummary
        {
            public int Id { get; set; }
            public string Supplier { get; set; } = string.Empty;
            public DateTime OrderDate { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal TotalAmount { get; set; }
        }
    }
}
