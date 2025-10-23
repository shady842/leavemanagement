using System.ComponentModel.DataAnnotations.Schema;

namespace leavemanagement.Models
{
    public class MenuItemIngredient
    {
        public int Id { get; set; }

        public int MenuItemId { get; set; }
        public MenuItem? MenuItem { get; set; }

        public int InventoryItemId { get; set; }
        public InventoryItem? InventoryItem { get; set; }

        [Column(TypeName = "decimal(18,3)")]
        public decimal Quantity { get; set; }

        public string Unit { get; set; } = string.Empty;
    }
}
