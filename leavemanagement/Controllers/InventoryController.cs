using leavemanagement.Data;
using leavemanagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace leavemanagement.Controllers
{
    public class InventoryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _context.InventoryItems
                .AsNoTracking()
                .OrderBy(i => i.Name)
                .Select(i => new InventoryIndexViewModel.InventoryItemRow
                {
                    Name = i.Name,
                    Unit = i.Unit,
                    QuantityOnHand = i.QuantityOnHand,
                    ReorderLevel = i.ReorderLevel,
                    CostPrice = i.CostPrice,
                    IsLowStock = i.QuantityOnHand <= i.ReorderLevel
                })
                .ToListAsync();

            var model = new InventoryIndexViewModel
            {
                Items = items
            };

            return View(model);
        }

        public async Task<IActionResult> PurchaseOrders()
        {
            var orders = await _context.PurchaseOrders
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .Include(o => o.Supplier)
                .Select(o => new PurchaseOrderListViewModel.PurchaseOrderSummary
                {
                    Id = o.Id,
                    Supplier = o.Supplier != null ? o.Supplier.Name : "Unknown",
                    OrderDate = o.OrderDate,
                    Status = o.Status.ToString(),
                    TotalAmount = o.TotalAmount
                })
                .ToListAsync();

            var model = new PurchaseOrderListViewModel
            {
                Orders = orders
            };

            return View(model);
        }
    }
}
