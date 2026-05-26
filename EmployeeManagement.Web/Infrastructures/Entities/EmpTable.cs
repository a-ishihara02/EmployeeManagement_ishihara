using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementWeb.Infrastructures.Entities;

[Table("emp_table")]
public class EmpTable
{
    [Column("id")]
    public int Id { get; set; }

    [Column("employee_no")]
    public string EmployeeNo { get; set; } = string.Empty;

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("gender")]
    public int Gender { get; set; }

    [Column("birth", TypeName = "date")]
    public DateOnly Birth { get; set; }

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("hire_date", TypeName = "date")]
    public DateOnly HireDate { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    [Column("dept_id")]
    public int DeptId { get; set; }

    [Column("status")]
    public int Status { get; set; }

    [Column("position")]
    public int Position { get; set; }

    public DeptTable? Dept { get; set; }
}