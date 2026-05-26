using EmployeeManagementWeb.Infrastructures.Entities;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementWeb.Infrastructures.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<EmpTable>> GetAllAsync(string sortBy, string order)
    {
        var query = _context.EmpTable
            .Include(e => e.Dept)
            .AsQueryable();

        bool desc = order == "desc";

        query = sortBy switch
        {
            "name" => desc ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
            "dept" => desc ? query.OrderByDescending(e => e.Dept!.DeptName) : query.OrderBy(e => e.Dept!.DeptName),
            "position" => desc ? query.OrderByDescending(e => e.Position) : query.OrderBy(e => e.Position),
            "status" => desc ? query.OrderByDescending(e => e.Status) : query.OrderBy(e => e.Status),
            "hireDate" => desc ? query.OrderByDescending(e => e.HireDate) : query.OrderBy(e => e.HireDate),
            _ => desc ? query.OrderByDescending(e => e.EmployeeNo) : query.OrderBy(e => e.EmployeeNo),
        };

        return await query.ToListAsync();
    }

    public async Task<EmpTable?> GetByIdAsync(int id)
    {
        return await _context.EmpTable
            .Include(e => e.Dept)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task CreateAsync(EmpTable employee)
    {
        _context.EmpTable.Add(employee);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(EmpTable employee)
    {
        _context.EmpTable.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _context.EmpTable.FindAsync(id);

        if (employee != null)
        {
            _context.EmpTable.Remove(employee);
            await _context.SaveChangesAsync();
        }
    }
}