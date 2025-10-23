using leavemanagement.Models;

namespace leavemanagement.ViewModels
{
    public class AccountingOverviewViewModel
    {
        public IList<AccountBalance> AccountBalances { get; set; } = new List<AccountBalance>();
        public IList<JournalEntrySummary> RecentJournalEntries { get; set; } = new List<JournalEntrySummary>();
        public decimal NetIncome { get; set; }

        public class AccountBalance
        {
            public string Code { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;
            public AccountType AccountType { get; set; }
            public decimal Balance { get; set; }
        }

        public class JournalEntrySummary
        {
            public DateTime EntryDate { get; set; }
            public string Reference { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal TotalDebit { get; set; }
            public decimal TotalCredit { get; set; }
        }
    }
}
