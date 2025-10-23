using System.ComponentModel.DataAnnotations;

namespace leavemanagement.Models
{
    public enum OrderStatus
    {
        Draft,
        InProgress,
        Served,
        Paid,
        Cancelled
    }

    public enum PaymentStatus
    {
        Unpaid,
        Partial,
        Paid
    }

    public enum PaymentMethod
    {
        Cash,
        Card,
        Mobile,
        Voucher,
        Mixed
    }

    public enum PurchaseOrderStatus
    {
        Draft,
        Submitted,
        Received,
        Cancelled
    }

    public enum InventoryTransactionType
    {
        Purchase,
        Sale,
        Adjustment,
        Waste
    }

    public enum AccountType
    {
        [Display(Name = "Asset")]
        Asset,
        [Display(Name = "Liability")]
        Liability,
        [Display(Name = "Equity")]
        Equity,
        [Display(Name = "Revenue")]
        Revenue,
        [Display(Name = "Expense")]
        Expense,
        [Display(Name = "Cost of Goods Sold")]
        CostOfGoodsSold
    }
}
