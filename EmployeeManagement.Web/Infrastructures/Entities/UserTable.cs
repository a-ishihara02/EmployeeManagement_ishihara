using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementWeb.Infrastructures.Entities;

[Table("user_table")]
public class UserTable
{
    [Column("id")]
    public int Id { get; set; }

    [Column("employee_no")]
    public string EmployeeNo { get; set; } = string.Empty;

    [Column("password")]
    public string Password { get; set; } = string.Empty;
}