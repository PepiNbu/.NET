using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PFT.Data;
using PFT.Models.Entities;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0))));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = true;
        options.Password.RequireUppercase = true;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/Login";
});

builder.Services.AddScoped<PFT.Services.IAccountService, PFT.Services.AccountService>();
builder.Services.AddScoped<PFT.Services.ICategoryService, PFT.Services.CategoryService>();
builder.Services.AddScoped<PFT.Services.ITransactionService, PFT.Services.TransactionService>();
builder.Services.AddScoped<PFT.Services.IBudgetService, PFT.Services.BudgetService>();
builder.Services.AddScoped<PFT.Services.IReportService, PFT.Services.ReportService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Handle 404 and other non-success status codes with a friendly page
app.UseStatusCodePagesWithReExecute("/Home/NotFound");

if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed demo data (runs only when the database is empty)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    await DbInitializer.SeedAsync(scope.ServiceProvider);
}

app.Run();