using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagement.Models;

public class Employee
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Employee Name")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Range(22, 50)]
    public int Age { get; set; }

    [Required]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }

    [Required]
    [StringLength(100)]
    public string Role { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Joining")]
    public DateTime DateOfJoining { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Date of Leaving")]
    public DateTime? DateOfLeaving { get; set; }

    [Display(Name = "Is Active")]
    public bool IsActive { get; set; } = true;

    [Range(0, int.MaxValue)]
    [Display(Name = "Salary")]
    public int? Salary { get; set; }
}
