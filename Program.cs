using InsureeController.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Register DbContext
builder.Services.AddDbContext<InsuranceContext>(options =>
    options.UseSqlite("Data Source=App_Data/InsuranceDB.db"));

// Add controllers with views
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Default route points to Insuree/Create
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Insuree}/{action=Create}/{id?}");

app.Run();
