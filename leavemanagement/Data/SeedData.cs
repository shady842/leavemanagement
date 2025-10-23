using System.Collections.Generic;
using System.Linq;
using leavemanagement.Models;
using Microsoft.EntityFrameworkCore;

namespace leavemanagement.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            if (await context.MenuCategories.AnyAsync())
            {
                return;
            }

            var categories = new[]
            {
                new MenuCategory { Name = "Starters", Description = "Appetizers and sharables" },
                new MenuCategory { Name = "Mains", Description = "Signature entrées" },
                new MenuCategory { Name = "Drinks", Description = "Beverages and cocktails" }
            };
            context.MenuCategories.AddRange(categories);

            var suppliers = new[]
            {
                new Supplier
                {
                    Name = "Fresh Farms Produce",
                    ContactName = "Ava Patel",
                    PhoneNumber = "+1 555-1000",
                    Email = "sales@freshfarms.local"
                },
                new Supplier
                {
                    Name = "Coastal Seafood Co.",
                    ContactName = "Leo Martinez",
                    PhoneNumber = "+1 555-2000",
                    Email = "orders@coastalseafood.local"
                }
            };
            context.Suppliers.AddRange(suppliers);

            var inventoryItems = new[]
            {
                new InventoryItem { Name = "Tomatoes", Unit = "kg", QuantityOnHand = 25m, ReorderLevel = 8m, CostPrice = 2.75m },
                new InventoryItem { Name = "Mozzarella", Unit = "kg", QuantityOnHand = 15m, ReorderLevel = 5m, CostPrice = 6.40m },
                new InventoryItem { Name = "Basil", Unit = "bunch", QuantityOnHand = 30m, ReorderLevel = 10m, CostPrice = 1.20m },
                new InventoryItem { Name = "Ribeye Steak", Unit = "kg", QuantityOnHand = 12m, ReorderLevel = 6m, CostPrice = 18.50m },
                new InventoryItem { Name = "House Red Wine", Unit = "bottle", QuantityOnHand = 48m, ReorderLevel = 20m, CostPrice = 7.80m }
            };
            context.InventoryItems.AddRange(inventoryItems);

            var tables = new[]
            {
                new RestaurantTable { Name = "Table 1", Capacity = 4 },
                new RestaurantTable { Name = "Table 2", Capacity = 2 },
                new RestaurantTable { Name = "Table 3", Capacity = 6 }
            };
            context.RestaurantTables.AddRange(tables);

            var accounts = new[]
            {
                new Account { Code = "1000", Name = "Cash on Hand", AccountType = AccountType.Asset },
                new Account { Code = "1200", Name = "Inventory", AccountType = AccountType.Asset },
                new Account { Code = "2000", Name = "Accounts Payable", AccountType = AccountType.Liability },
                new Account { Code = "4000", Name = "Food Sales", AccountType = AccountType.Revenue },
                new Account { Code = "4050", Name = "Beverage Sales", AccountType = AccountType.Revenue },
                new Account { Code = "5000", Name = "Cost of Goods Sold", AccountType = AccountType.CostOfGoodsSold },
                new Account { Code = "6000", Name = "Operating Expenses", AccountType = AccountType.Expense }
            };
            context.Accounts.AddRange(accounts);

            await context.SaveChangesAsync();

            var startersCategory = categories.First(c => c.Name == "Starters");
            var mainsCategory = categories.First(c => c.Name == "Mains");
            var drinksCategory = categories.First(c => c.Name == "Drinks");

            var tomatoes = inventoryItems.First(i => i.Name == "Tomatoes");
            var mozzarella = inventoryItems.First(i => i.Name == "Mozzarella");
            var basil = inventoryItems.First(i => i.Name == "Basil");
            var steak = inventoryItems.First(i => i.Name == "Ribeye Steak");
            var wine = inventoryItems.First(i => i.Name == "House Red Wine");

            var menuItems = new List<MenuItem>
            {
                new MenuItem
                {
                    Name = "Bruschetta",
                    Description = "Grilled bread topped with marinated tomatoes",
                    Price = 9.50m,
                    MenuCategoryId = startersCategory.Id,
                    Ingredients = new List<MenuItemIngredient>
                    {
                        new MenuItemIngredient { InventoryItemId = tomatoes.Id, Quantity = 0.18m, Unit = "kg" },
                        new MenuItemIngredient { InventoryItemId = basil.Id, Quantity = 0.5m, Unit = "bunch" }
                    }
                },
                new MenuItem
                {
                    Name = "Margherita Pizza",
                    Description = "San Marzano tomatoes, mozzarella, and basil",
                    Price = 14.00m,
                    MenuCategoryId = mainsCategory.Id,
                    Ingredients = new List<MenuItemIngredient>
                    {
                        new MenuItemIngredient { InventoryItemId = tomatoes.Id, Quantity = 0.25m, Unit = "kg" },
                        new MenuItemIngredient { InventoryItemId = mozzarella.Id, Quantity = 0.30m, Unit = "kg" },
                        new MenuItemIngredient { InventoryItemId = basil.Id, Quantity = 0.6m, Unit = "bunch" }
                    }
                },
                new MenuItem
                {
                    Name = "Grilled Ribeye",
                    Description = "12oz ribeye with garlic butter",
                    Price = 32.00m,
                    MenuCategoryId = mainsCategory.Id,
                    Ingredients = new List<MenuItemIngredient>
                    {
                        new MenuItemIngredient { InventoryItemId = steak.Id, Quantity = 0.34m, Unit = "kg" }
                    }
                },
                new MenuItem
                {
                    Name = "House Red Wine",
                    Description = "Glass of premium blended red wine",
                    Price = 11.00m,
                    MenuCategoryId = drinksCategory.Id,
                    Ingredients = new List<MenuItemIngredient>
                    {
                        new MenuItemIngredient { InventoryItemId = wine.Id, Quantity = 1m, Unit = "bottle" }
                    }
                }
            };

            context.MenuItems.AddRange(menuItems);
            await context.SaveChangesAsync();

            var produceSupplier = suppliers.First();
            var purchaseOrder = new PurchaseOrder
            {
                SupplierId = produceSupplier.Id,
                OrderDate = DateTime.UtcNow.AddDays(-3),
                Status = PurchaseOrderStatus.Submitted,
                Items = new List<PurchaseOrderItem>
                {
                    new PurchaseOrderItem { InventoryItemId = tomatoes.Id, Quantity = 30m, UnitCost = 2.60m },
                    new PurchaseOrderItem { InventoryItemId = basil.Id, Quantity = 40m, UnitCost = 1.10m }
                }
            };
            purchaseOrder.TotalAmount = purchaseOrder.Items.Sum(i => i.Quantity * i.UnitCost);
            context.PurchaseOrders.Add(purchaseOrder);

            await context.SaveChangesAsync();

            var table1 = tables.First();
            var pizza = menuItems.First(m => m.Name == "Margherita Pizza");
            var ribeye = menuItems.First(m => m.Name == "Grilled Ribeye");
            var wineItem = menuItems.First(m => m.Name == "House Red Wine");

            var salesOrder = new SalesOrder
            {
                OrderNumber = "TBL-1001",
                PlacedAt = DateTime.UtcNow.AddHours(-5),
                Status = OrderStatus.Paid,
                PaymentStatus = PaymentStatus.Paid,
                RestaurantTableId = table1.Id,
                Subtotal = 89.00m,
                Tax = 8.45m,
                Discount = 0m,
                Total = 97.45m,
                Items = new List<SalesOrderItem>
                {
                    new SalesOrderItem { MenuItemId = pizza.Id, Quantity = 3, UnitPrice = 14.00m },
                    new SalesOrderItem { MenuItemId = ribeye.Id, Quantity = 1, UnitPrice = 32.00m },
                    new SalesOrderItem { MenuItemId = wineItem.Id, Quantity = 2, UnitPrice = 11.00m }
                },
                Payments = new List<Payment>
                {
                    new Payment
                    {
                        Amount = 97.45m,
                        Method = PaymentMethod.Card,
                        Reference = "AUTH-53219",
                        PaidAt = DateTime.UtcNow.AddHours(-4)
                    }
                }
            };

            context.SalesOrders.Add(salesOrder);
            await context.SaveChangesAsync();

            var cash = accounts.First(a => a.Code == "1000");
            var inventory = accounts.First(a => a.Code == "1200");
            var foodSales = accounts.First(a => a.Code == "4000");
            var beverageSales = accounts.First(a => a.Code == "4050");
            var cogs = accounts.First(a => a.Code == "5000");

            var journalEntry = new JournalEntry
            {
                EntryDate = DateTime.UtcNow.AddHours(-4),
                Reference = "SO TBL-1001",
                Description = "Recording restaurant sale",
                Lines = new List<JournalEntryLine>
                {
                    new JournalEntryLine { AccountId = cash.Id, Debit = 97.45m, Credit = 0m, Memo = "Cash received" },
                    new JournalEntryLine { AccountId = foodSales.Id, Debit = 0m, Credit = 78.00m, Memo = "Food revenue" },
                    new JournalEntryLine { AccountId = beverageSales.Id, Debit = 0m, Credit = 19.45m, Memo = "Beverage revenue" },
                    new JournalEntryLine { AccountId = cogs.Id, Debit = 32.60m, Credit = 0m, Memo = "Cost of goods sold" },
                    new JournalEntryLine { AccountId = inventory.Id, Debit = 0m, Credit = 32.60m, Memo = "Inventory relief" }
                }
            };

            context.JournalEntries.Add(journalEntry);
            await context.SaveChangesAsync();
        }
    }
}
