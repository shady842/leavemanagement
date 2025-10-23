using leavemanagement.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace leavemanagement.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MenuCategory> MenuCategories => Set<MenuCategory>();
        public DbSet<MenuItem> MenuItems => Set<MenuItem>();
        public DbSet<MenuItemIngredient> MenuItemIngredients => Set<MenuItemIngredient>();
        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
        public DbSet<StockTransaction> StockTransactions => Set<StockTransaction>();
        public DbSet<Supplier> Suppliers => Set<Supplier>();
        public DbSet<PurchaseOrder> PurchaseOrders => Set<PurchaseOrder>();
        public DbSet<PurchaseOrderItem> PurchaseOrderItems => Set<PurchaseOrderItem>();
        public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();
        public DbSet<SalesOrderItem> SalesOrderItems => Set<SalesOrderItem>();
        public DbSet<Payment> Payments => Set<Payment>();
        public DbSet<RestaurantTable> RestaurantTables => Set<RestaurantTable>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
        public DbSet<JournalEntryLine> JournalEntryLines => Set<JournalEntryLine>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<MenuItem>()
                .HasIndex(m => new { m.MenuCategoryId, m.Name })
                .IsUnique();

            builder.Entity<MenuItemIngredient>()
                .HasOne(i => i.MenuItem)
                .WithMany(m => m.Ingredients)
                .HasForeignKey(i => i.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<MenuItemIngredient>()
                .HasOne(i => i.InventoryItem)
                .WithMany(i => i.Ingredients)
                .HasForeignKey(i => i.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<InventoryItem>()
                .HasIndex(i => i.Name)
                .IsUnique();

            builder.Entity<PurchaseOrder>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.PurchaseOrders)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<PurchaseOrderItem>()
                .HasOne(i => i.InventoryItem)
                .WithMany(i => i.PurchaseOrderItems)
                .HasForeignKey(i => i.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<SalesOrder>()
                .HasIndex(o => o.OrderNumber)
                .IsUnique();

            builder.Entity<SalesOrder>()
                .HasOne(o => o.RestaurantTable)
                .WithMany(t => t.SalesOrders)
                .HasForeignKey(o => o.RestaurantTableId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<SalesOrderItem>()
                .HasOne(i => i.SalesOrder)
                .WithMany(o => o.Items)
                .HasForeignKey(i => i.SalesOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<SalesOrderItem>()
                .HasOne(i => i.MenuItem)
                .WithMany(m => m.SalesOrderItems)
                .HasForeignKey(i => i.MenuItemId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Payment>()
                .HasOne(p => p.SalesOrder)
                .WithMany(o => o.Payments)
                .HasForeignKey(p => p.SalesOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Account>()
                .HasIndex(a => a.Code)
                .IsUnique();

            builder.Entity<JournalEntryLine>()
                .HasOne(l => l.JournalEntry)
                .WithMany(j => j.Lines)
                .HasForeignKey(l => l.JournalEntryId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<JournalEntryLine>()
                .HasOne(l => l.Account)
                .WithMany(a => a.JournalEntryLines)
                .HasForeignKey(l => l.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
