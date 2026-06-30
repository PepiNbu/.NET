using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PFT.Models.Entities;
using PFT.Models.Enums;

namespace PFT.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<ApplicationUser>(options)
{
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<Budget> Budgets => Set<Budget>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // ── Identity table names ──────────────────────────────────────────────
        builder.Entity<ApplicationUser>().ToTable("users");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRole>().ToTable("roles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("user_roles");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("user_claims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("user_logins");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("role_claims");
        builder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("user_tokens");

        // ── Account ──────────────────────────────────────────────────────────
        // Cascade: deleting a user removes all their accounts
        builder.Entity<Account>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Account>()
            .Property(a => a.Balance)
            .HasColumnType("decimal(18,2)");

        // ── Category ─────────────────────────────────────────────────────────
        // Fix 1: unique name per user.
        // MySQL treats NULL != NULL in unique indexes, so multiple system categories
        // (UserId = NULL) can coexist — no filter needed.
        builder.Entity<Category>()
            .HasIndex(c => new { c.UserId, c.Name })
            .IsUnique();

        // Restrict delete if category still has transactions (enforced at service layer too)
        builder.Entity<Category>()
            .HasMany(c => c.Transactions)
            .WithOne(t => t.Category)
            .HasForeignKey(t => t.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // ── Transaction ───────────────────────────────────────────────────────
        // Restrict delete on transfer target account to avoid accidental cascade
        builder.Entity<Transaction>()
            .HasOne(t => t.ToAccount)
            .WithMany()
            .HasForeignKey(t => t.ToAccountId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Transaction>()
            .Property(t => t.Amount)
            .HasColumnType("decimal(18,2)");

        // ── Budget ────────────────────────────────────────────────────────────
        // One budget per user + category + month + year
        builder.Entity<Budget>()
            .HasIndex(b => new { b.UserId, b.CategoryId, b.Month, b.Year })
            .IsUnique();

        builder.Entity<Budget>()
            .Property(b => b.MonthlyLimit)
            .HasColumnType("decimal(18,2)");

        // ── Seed data ─────────────────────────────────────────────────────────
        SeedCategories(builder);
    }

    private static void SeedCategories(ModelBuilder builder)
    {
        builder.Entity<Category>().HasData(
            // Expense categories
            new Category { Id = 1,  Name = "Храна",            Icon = "🍔", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 2,  Name = "Наем",             Icon = "🏠", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 3,  Name = "Транспорт",        Icon = "🚗", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 4,  Name = "Забавление",       Icon = "🎬", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 5,  Name = "Здраве",           Icon = "💊", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 6,  Name = "Облекло",          Icon = "👕", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 7,  Name = "Комунални услуги", Icon = "💡", Type = CategoryType.Expense, IsDefault = true },
            new Category { Id = 8,  Name = "Друго (разход)",   Icon = "📦", Type = CategoryType.Expense, IsDefault = true },
            // Income categories
            new Category { Id = 9,  Name = "Заплата",          Icon = "💼", Type = CategoryType.Income,  IsDefault = true },
            new Category { Id = 10, Name = "Бонус",            Icon = "🎁", Type = CategoryType.Income,  IsDefault = true },
            new Category { Id = 11, Name = "Инвестиции",       Icon = "📈", Type = CategoryType.Income,  IsDefault = true },
            new Category { Id = 12, Name = "Друго (приход)",   Icon = "💰", Type = CategoryType.Income,  IsDefault = true },
            // Fix 2: system Transfer category — auto-assigned by TransactionService to all Transfer transactions
            new Category { Id = 99, Name = "Превод",           Icon = "↔",  Type = CategoryType.Expense, IsDefault = true }
        );
    }
}
