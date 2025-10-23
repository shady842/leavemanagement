namespace leavemanagement.ViewModels
{
    public class InventoryIndexViewModel
    {
        public IList<InventoryItemRow> Items { get; set; } = new List<InventoryItemRow>();

        public class InventoryItemRow
        {
            public string Name { get; set; } = string.Empty;
            public string Unit { get; set; } = string.Empty;
            public decimal QuantityOnHand { get; set; }
            public decimal ReorderLevel { get; set; }
            public decimal CostPrice { get; set; }
            public bool IsLowStock { get; set; }
        }
    }
}
