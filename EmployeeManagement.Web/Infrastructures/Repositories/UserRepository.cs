using EmployeeManagementWeb.Infrastructures.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementWeb.Infrastructures.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserTable>> GetAllAsync()
    {
        return await _context.UserTable
            .OrderBy(u => u.EmployeeNo)
            .ToListAsync();
    }

    public async Task<UserTable?> GetByIdAsync(int id)
    {
        return await _context.UserTable.FindAsync(id);
    }

    public async Task<UserTable?> LoginAsync(string employeeNo, string password)
    {
        return await _context.UserTable
            .FirstOrDefaultAsync(u =>
                u.EmployeeNo == employeeNo &&
                u.Password == password);
    }

    public async Task<bool> ExistsAsync(string employeeNo)
    {
        return await _context.UserTable
            .AnyAsync(u => u.EmployeeNo == employeeNo);
    }

    public async Task CreateAsync(UserTable user)
    {
        _context.UserTable.Add(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(UserTable user)
    {
        _context.UserTable.Update(user);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var user = await _context.UserTable.FindAsync(id);

        if (user != null)
        {
            _context.UserTable.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}