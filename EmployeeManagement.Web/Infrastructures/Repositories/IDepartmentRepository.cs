using EmployeeManagementWeb.Infrastructures.Entities;

namespace EmployeeManagementWeb.Infrastructures.Repositories;

public interface IDepartmentRepository
{
    Task<List<DeptTable>> GetAllAsync(string sortBy, string order);
    Task<DeptTable?> GetByIdAsync(int id);
    Task CreateAsync(DeptTable department);
    Task UpdateAsync(DeptTable department);
    Task DeleteAsync(int id);
}