using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configuration for Roles and Audit log
builder.Services.Configure<EmployeeManagement.Controllers.RoleOptions>(
    builder.Configuration.GetSection("RoleOptions"));
builder.Services.Configure<EmployeeManagement.Services.AuditLogOptions>(
    builder.Configuration.GetSection("AuditLog"));

// EF Core setup (SQL Server via connection string; fallback to Sqlite)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (!string.IsNullOrWhiteSpace(connectionString))
{
    builder.Services.AddDbContext<EmployeeManagement.Data.AppDbContext>(options =>
        options.UseSqlServer(connectionString));
}
else
{
    var sqlitePath = Path.Combine(AppContext.BaseDirectory, "app.db");
    builder.Services.AddDbContext<EmployeeManagement.Data.AppDbContext>(options =>
        options.UseSqlite($"Data Source={sqlitePath}"));
}

builder.Services.AddScoped<EmployeeManagement.Services.IAuditLogger, EmployeeManagement.Services.AuditLogger>();

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Employees}/{action=Index}/{id?}");

// Ensure database is created and seed departments
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EmployeeManagement.Data.AppDbContext>();
    db.Database.EnsureCreated();
    if (!db.Departments.Any())
    {
        db.Departments.AddRange(
            new EmployeeManagement.Models.Department { Name = "Engineering" },
            new EmployeeManagement.Models.Department { Name = "HR" },
            new EmployeeManagement.Models.Department { Name = "Finance" },
            new EmployeeManagement.Models.Department { Name = "Sales" }
        );
        db.SaveChanges();
    }
}

app.Run();
