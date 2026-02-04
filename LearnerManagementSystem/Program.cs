using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using LearnerManagementSystem.Models; // Make sure your DbContext is in this namespace

var builder = WebApplication.CreateBuilder(args);

// =============================
// Add services to the container
// =============================
builder.Services.AddControllersWithViews();

// Configure EF Core with SQL Server
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

var app = builder.Build();

// =============================
// DATABASE SEEDING
// =============================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        DbInitializer.Initialize(context); // Make sure this exists
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while seeding the database.");
    }
}

// =============================
// HTTP REQUEST PIPELINE
// =============================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();   // Serve CSS, JS, images, etc.

app.UseRouting();

app.UseAuthorization();

// =============================
// MVC ROUTING
// =============================
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// =============================
// Run the application
// =============================
app.Run();
