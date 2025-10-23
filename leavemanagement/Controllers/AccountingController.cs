using leavemanagement.Data;
using leavemanagement.Models;
using leavemanagement.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace leavemanagement.Controllers
{
    public class AccountingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountingController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var accountBalances = await _context.Accounts
                .AsNoTracking()
                .OrderBy(a => a.Code)
                .Select(a => new AccountingOverviewViewModel.AccountBalance
                {
                    Code = a.Code,
                    Name = a.Name,
                    AccountType = a.AccountType,
                    Balance = a.JournalEntryLines.Sum(l => l.Debit - l.Credit)
                })
                .ToListAsync();

            var revenue = accountBalances
                .Where(a => a.AccountType == AccountType.Revenue)
                .Sum(a => a.Balance * -1);

            var expenses = accountBalances
                .Where(a => a.AccountType == AccountType.Expense || a.AccountType == AccountType.CostOfGoodsSold)
                .Sum(a => a.Balance);

            var journalEntries = await _context.JournalEntries
                .AsNoTracking()
                .OrderByDescending(j => j.EntryDate)
                .Take(10)
                .Select(j => new AccountingOverviewViewModel.JournalEntrySummary
                {
                    EntryDate = j.EntryDate,
                    Reference = j.Reference ?? string.Empty,
                    Description = j.Description ?? string.Empty,
                    TotalDebit = j.Lines.Sum(l => l.Debit),
                    TotalCredit = j.Lines.Sum(l => l.Credit)
                })
                .ToListAsync();

            var model = new AccountingOverviewViewModel
            {
                AccountBalances = accountBalances,
                RecentJournalEntries = journalEntries,
                NetIncome = revenue - expenses
            };

            return View(model);
        }
    }
}
