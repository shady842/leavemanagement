using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace leavemanagement.Models
{
    public class Account
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public AccountType AccountType { get; set; }

        public ICollection<JournalEntryLine> JournalEntryLines { get; set; } = new HashSet<JournalEntryLine>();
    }

    public class JournalEntry
    {
        public int Id { get; set; }

        public DateTime EntryDate { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string? Reference { get; set; }

        [MaxLength(500)]
        public string? Description { get; set; }

        public ICollection<JournalEntryLine> Lines { get; set; } = new HashSet<JournalEntryLine>();
    }

    public class JournalEntryLine
    {
        public int Id { get; set; }

        public int JournalEntryId { get; set; }
        public JournalEntry? JournalEntry { get; set; }

        public int AccountId { get; set; }
        public Account? Account { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Debit { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Credit { get; set; }

        [MaxLength(500)]
        public string? Memo { get; set; }
    }
}
