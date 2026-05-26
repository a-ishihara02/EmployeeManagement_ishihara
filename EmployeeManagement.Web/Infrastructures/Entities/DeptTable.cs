using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementWeb.Infrastructures.Entities;

[Table("dept_table")]
public class DeptTable
{
    [Column("id")]
    public int Id { get; set; }

    [Column("dept_name")]
    public string DeptName { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("updated_at")]
    public DateTime UpdatedAt { get; set; }

    public List<EmpTable> Employees { get; set; } = new();

}