using EmployeeManagement.Data;
using EmployeeManagement.Models;
using EmployeeManagement.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace EmployeeManagement.Controllers;

public class EmployeesController : Controller
{
    private readonly AppDbContext _db;
    private readonly IAuditLogger _auditLogger;
    private readonly string[] _roles;

    public EmployeesController(AppDbContext db, IAuditLogger auditLogger, IOptions<RoleOptions> roleOptions)
    {
        _db = db;
        _auditLogger = auditLogger;
        _roles = roleOptions.Value.Roles ?? Array.Empty<string>();
    }

    // GET: /Employees
    public async Task<IActionResult> Index()
    {
        var employees = await _db.Employees.Include(e => e.Department).ToListAsync();
        ViewBag.Departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        ViewBag.Roles = _roles;
        return View(employees);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Employee input)
    {
        if (!ModelState.IsValid)
        {
            await _auditLogger.LogErrorAsync("Validation failed while saving employee");
            return BadRequest(ModelState);
        }

        try
        {
            if (input.Id == 0)
            {
                _db.Employees.Add(input);
                await _auditLogger.LogInfoAsync("Employee saved (Click of save button)");
            }
            else
            {
                var existing = await _db.Employees.FindAsync(input.Id);
                if (existing == null) return NotFound();

                existing.Name = input.Name;
                existing.Age = input.Age;
                existing.DepartmentId = input.DepartmentId;
                existing.Role = input.Role;
                existing.DateOfJoining = input.DateOfJoining;
                existing.DateOfLeaving = input.DateOfLeaving;
                existing.IsActive = input.IsActive;
                existing.Salary = input.Salary;

                await _auditLogger.LogInfoAsync("Employee updated (Click of save button)");
            }

            await _db.SaveChangesAsync();
            var list = await _db.Employees.Include(e => e.Department).ToListAsync();
            return PartialView("_Grid", list);
        }
        catch (Exception ex)
        {
            await _auditLogger.LogErrorAsync("Exception occurred while saving employee", ex);
            return StatusCode(500, "Error while saving employee");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _db.Employees.FindAsync(id);
        if (employee == null) return NotFound();

        employee.IsActive = false;
        await _db.SaveChangesAsync();
        await _auditLogger.LogInfoAsync("Employee Deleted (Inactivation of Employee)");

        var list = await _db.Employees.Include(e => e.Department).ToListAsync();
        return PartialView("_Grid", list);
    }

    public async Task<IActionResult> Get(int id)
    {
        var employee = await _db.Employees.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null) return NotFound();
        return Json(employee);
    }
}

public class RoleOptions
{
    public string[]? Roles { get; set; }
}
