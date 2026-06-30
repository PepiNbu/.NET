using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PFT.Models.Entities;
using PFT.Models.Enums;

namespace PFT.Data;

/// <summary>
/// Seeds demo data on first run (only when the users table is empty).
/// </summary>
public static class DbInitializer
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db          = services.GetRequiredService<AppDbContext>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // Nothing to do if demo data is already present
        // (checked per-user below, after ensuring the user exists)

        // ── User ────────────────────────────────────────────────────────────
        const string demoEmail = "ivan@pft.bg";
        const string demoPass  = "Test123!";

        var user = await userManager.FindByEmailAsync(demoEmail);
        if (user == null)
        {
            user = new ApplicationUser
            {
                UserName = demoEmail,
                Email    = demoEmail,
                FullName = "Иван Петров",
                EmailConfirmed = true
            };
            var result = await userManager.CreateAsync(user, demoPass);
            if (!result.Succeeded)
                throw new Exception("DbInitializer: failed to create demo user: " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
        }

        var userId = user.Id;

        // Skip if this user already has accounts (re-run guard)
        if (await db.Accounts.AnyAsync(a => a.UserId == userId)) return;

        // ── Accounts ────────────────────────────────────────────────────────
        // Balances are pre-computed to match the transactions inserted below.
        var acc1 = new Account { UserId = userId, Name = "Разплащателна сметка", Type = AccountType.Bank,    Currency = "EUR", Balance = 5385.00m };
        var acc2 = new Account { UserId = userId, Name = "Спестовна сметка",     Type = AccountType.Savings, Currency = "EUR", Balance = 7500.00m };
        var acc3 = new Account { UserId = userId, Name = "Кеш",                  Type = AccountType.Cash,    Currency = "EUR", Balance =  130.00m };

        db.Accounts.AddRange(acc1, acc2, acc3);
        await db.SaveChangesAsync();

        // ── Transactions ────────────────────────────────────────────────────
        // Category IDs (seeded in AppDbContext):
        //  1=Храна  2=Наем  3=Транспорт  4=Забавление  5=Здраве
        //  6=Облекло  7=Комунални  8=Друго-разход
        //  9=Заплата  10=Бонус  11=Инвестиции  12=Друго-приход  99=Превод

        var transactions = new List<Transaction>
        {
            // ── March 2026 ──────────────────────────────────────────────────
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=9,  Type=TransactionType.Income,  Amount=3800m, Date=new DateOnly(2026,3,1),  Note="Заплата март" },
            new() { UserId=userId, AccountId=acc2.Id, CategoryId=12, Type=TransactionType.Income,  Amount=5000m, Date=new DateOnly(2026,3,1),  Note="Начален баланс спестявания" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=12, Type=TransactionType.Income,  Amount=500m,  Date=new DateOnly(2026,3,1),  Note="Начален кеш" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=2,  Type=TransactionType.Expense, Amount=850m,  Date=new DateOnly(2026,3,3),  Note="Наем март" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=1,  Type=TransactionType.Expense, Amount=185m,  Date=new DateOnly(2026,3,10), Note="Хранителни стоки" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=1,  Type=TransactionType.Expense, Amount=95m,   Date=new DateOnly(2026,3,12), Note="Пазар" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=99, Type=TransactionType.Transfer, Amount=1000m, Date=new DateOnly(2026,3,15), Note="Превод към спестявания", ToAccountId=acc2.Id },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=3,  Type=TransactionType.Expense, Amount=75m,   Date=new DateOnly(2026,3,18), Note="Гориво" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=3,  Type=TransactionType.Expense, Amount=40m,   Date=new DateOnly(2026,3,22), Note="Автобус" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=7,  Type=TransactionType.Expense, Amount=160m,  Date=new DateOnly(2026,3,25), Note="Ток и вода март" },

            // ── April 2026 ──────────────────────────────────────────────────
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=9,  Type=TransactionType.Income,  Amount=3800m, Date=new DateOnly(2026,4,1),  Note="Заплата април" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=2,  Type=TransactionType.Expense, Amount=850m,  Date=new DateOnly(2026,4,3),  Note="Наем април" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=1,  Type=TransactionType.Expense, Amount=210m,  Date=new DateOnly(2026,4,8),  Note="Хранителни стоки" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=1,  Type=TransactionType.Expense, Amount=85m,   Date=new DateOnly(2026,4,12), Note="Пазар" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=99, Type=TransactionType.Transfer, Amount=1500m, Date=new DateOnly(2026,4,14), Note="Превод към спестявания", ToAccountId=acc2.Id },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=3,  Type=TransactionType.Expense, Amount=90m,   Date=new DateOnly(2026,4,20), Note="Гориво" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=3,  Type=TransactionType.Expense, Amount=30m,   Date=new DateOnly(2026,4,25), Note="Транспорт" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=7,  Type=TransactionType.Expense, Amount=155m,  Date=new DateOnly(2026,4,22), Note="Ток и вода април" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=6,  Type=TransactionType.Expense, Amount=250m,  Date=new DateOnly(2026,4,28), Note="Дрехи - пролетен сезон" },

            // ── May 2026 ────────────────────────────────────────────────────
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=9,  Type=TransactionType.Income,  Amount=3800m, Date=new DateOnly(2026,5,1),  Note="Заплата май" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=2,  Type=TransactionType.Expense, Amount=850m,  Date=new DateOnly(2026,5,3),  Note="Наем май" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=1,  Type=TransactionType.Expense, Amount=70m,   Date=new DateOnly(2026,5,8),  Note="Пазар" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=1,  Type=TransactionType.Expense, Amount=175m,  Date=new DateOnly(2026,5,10), Note="Хранителни стоки" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=10, Type=TransactionType.Income,  Amount=500m,  Date=new DateOnly(2026,5,15), Note="Бонус за проект" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=3,  Type=TransactionType.Expense, Amount=85m,   Date=new DateOnly(2026,5,18), Note="Гориво" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=7,  Type=TransactionType.Expense, Amount=160m,  Date=new DateOnly(2026,5,20), Note="Ток и вода май" },
            new() { UserId=userId, AccountId=acc1.Id, CategoryId=4,  Type=TransactionType.Expense, Amount=120m,  Date=new DateOnly(2026,5,22), Note="Кино и вечеря" },
            new() { UserId=userId, AccountId=acc3.Id, CategoryId=4,  Type=TransactionType.Expense, Amount=50m,   Date=new DateOnly(2026,5,22), Note="Билети" },
        };

        db.Transactions.AddRange(transactions);
        await db.SaveChangesAsync();

        // ── Budgets (May 2026) ───────────────────────────────────────────────
        var budgets = new List<Budget>
        {
            new() { UserId=userId, CategoryId=1,  Month=5, Year=2026, MonthlyLimit=350m  }, // Храна
            new() { UserId=userId, CategoryId=2,  Month=5, Year=2026, MonthlyLimit=900m  }, // Наем
            new() { UserId=userId, CategoryId=3,  Month=5, Year=2026, MonthlyLimit=150m  }, // Транспорт
            new() { UserId=userId, CategoryId=4,  Month=5, Year=2026, MonthlyLimit=200m  }, // Забавление
            new() { UserId=userId, CategoryId=7,  Month=5, Year=2026, MonthlyLimit=180m  }, // Комунални
        };

        db.Budgets.AddRange(budgets);
        await db.SaveChangesAsync();
    }
}
