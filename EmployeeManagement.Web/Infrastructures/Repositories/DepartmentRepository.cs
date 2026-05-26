using EmployeeManagementWeb.Infrastructures.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementWeb.Infrastructures.Repositories;

public class DepartmentRepository : IDepartmentRepository
{
    private readonly AppDbContext _context;

    public DepartmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<DeptTable>> GetAllAsync(string sortBy, string order)
    {
        var query = _context.DeptTable
            .Include(d => d.Employees)
            .AsQueryable();

        bool desc = order == "desc";

        query = sortBy switch
        {
            "name" => desc ? query.OrderByDescending(d => d.DeptName) : query.OrderBy(d => d.DeptName),
            "count" => desc ? query.OrderByDescending(d => d.Employees.Count) : query.OrderBy(d => d.Employees.Count),
            "createdAt" => desc ? query.OrderByDescending(d => d.CreatedAt) : query.OrderBy(d => d.CreatedAt),
            "updatedAt" => desc ? query.OrderByDescending(d => d.UpdatedAt) : query.OrderBy(d => d.UpdatedAt),
            _ => desc ? query.OrderByDescending(d => d.Id) : query.OrderBy(d => d.Id),
        };

        return await query.ToListAsync();
    }

    public async Task<DeptTable?> GetByIdAsync(int id)
    {
        return await _context.DeptTable
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task CreateAsync(DeptTable department)
    {
        _context.DeptTable.Add(department);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(DeptTable department)
    {
        _context.DeptTable.Update(department);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var department = await _context.DeptTable.FindAsync(id);

        if (department != null)
        {
            _context.DeptTable.Remove(department);
            await _context.SaveChangesAsync();
        }
    }
}