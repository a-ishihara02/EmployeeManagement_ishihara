using EmployeeManagementWeb.Infrastructures.Entities;

namespace EmployeeManagementWeb.Infrastructures.Repositories;

public interface IEmployeeRepository
{
    Task<List<EmpTable>> GetAllAsync(string sortBy, string order);
    Task<EmpTable?> GetByIdAsync(int id);
    Task CreateAsync(EmpTable employee);
    Task UpdateAsync(EmpTable employee);
    Task DeleteAsync(int id);
}