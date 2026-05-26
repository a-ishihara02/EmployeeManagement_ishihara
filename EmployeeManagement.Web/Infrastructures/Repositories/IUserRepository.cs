using EmployeeManagementWeb.Infrastructures.Entities;

namespace EmployeeManagementWeb.Infrastructures.Repositories;

public interface IUserRepository
{
    Task<List<UserTable>> GetAllAsync();
    Task<UserTable?> GetByIdAsync(int id);
    Task<UserTable?> LoginAsync(string employeeNo, string password);
    Task<bool> ExistsAsync(string employeeNo);
    Task CreateAsync(UserTable user);
    Task UpdateAsync(UserTable user);
    Task DeleteAsync(int id);
}