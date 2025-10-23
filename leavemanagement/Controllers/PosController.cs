using leavemanagement.Data;
using leavemanagement.Models;
using leavemanagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace leavemanagement.Controllers
{
    public class PosController : Controller
    {
        private readonly ApplicationDbContext _context;
        public PosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var today = DateTime.UtcNow.Date;

            var todaysPaidOrders = await _context.SalesOrders
                .AsNoTracking()
                .Where(o => o.PlacedAt >= today && o.PaymentStatus == PaymentStatus.Paid)
                .Select(o => o.Total)
                .ToListAsync();

            var openOrders = await _context.SalesOrders
                .AsNoTracking()
                .CountAsync(o => o.Status != OrderStatus.Paid && o.Status != OrderStatus.Cancelled);

            var pendingPurchaseOrders = await _context.PurchaseOrders
                .AsNoTracking()
                .CountAsync(o => o.Status != PurchaseOrderStatus.Received && o.Status != PurchaseOrderStatus.Cancelled);

            var inventoryValue = await _context.InventoryItems
                .AsNoTracking()
                .Select(i => i.QuantityOnHand * i.CostPrice)
                .SumAsync();

            var lowStockItems = await _context.InventoryItems
                .AsNoTracking()
                .Where(i => i.QuantityOnHand <= i.ReorderLevel)
                .OrderBy(i => i.Name)
                .Select(i => new PosDashboardViewModel.InventorySnapshot
                {
                    Name = i.Name,
                    Unit = i.Unit,
                    QuantityOnHand = i.QuantityOnHand,
                    ReorderLevel = i.ReorderLevel
                })
                .ToListAsync();

            var recentOrders = await _context.SalesOrders
                .AsNoTracking()
                .OrderByDescending(o => o.PlacedAt)
                .Take(5)
                .Select(o => new PosDashboardViewModel.OrderSummary
                {
                    OrderNumber = o.OrderNumber,
                    PlacedAt = o.PlacedAt,
                    Total = o.Total,
                    Status = o.Status.ToString()
                })
                .ToListAsync();

            var recentJournalEntries = await _context.JournalEntries
                .AsNoTracking()
                .OrderByDescending(j => j.EntryDate)
                .Take(5)
                .Select(j => new PosDashboardViewModel.JournalSummary
                {
                    EntryDate = j.EntryDate,
                    Reference = j.Reference ?? string.Empty,
                    Description = j.Description ?? string.Empty,
                    TotalDebit = j.Lines.Sum(l => l.Debit),
                    TotalCredit = j.Lines.Sum(l => l.Credit)
                })
                .ToListAsync();

            var model = new PosDashboardViewModel
            {
                TodaySales = todaysPaidOrders.Sum(),
                OpenOrders = openOrders,
                PendingPurchaseOrders = pendingPurchaseOrders,
                InventoryValue = inventoryValue,
                LowStockItems = lowStockItems,
                RecentOrders = recentOrders,
                RecentJournalEntries = recentJournalEntries
            };

            return View(model);
        }
    }
}
