using EmployeeManagementWeb.Infrastructures.Entities;
using EmployeeManagementWeb.Infrastructures.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementWeb.Controllers;

public class DepartmentController : Controller
{
    private readonly IDepartmentRepository _departmentRepository;

    public DepartmentController(IDepartmentRepository departmentRepository)
    {
        _departmentRepository = departmentRepository;
    }

    public async Task<IActionResult> Index(
        int? selectedId,
        bool createMode = false,
        string sortBy = "id",
        string order = "asc")
    {
        var departments = await _departmentRepository.GetAllAsync(sortBy, order);

        DeptTable? selectedDepartment = null;

        if (selectedId != null)
        {
            selectedDepartment = await _departmentRepository.GetByIdAsync(selectedId.Value);
        }

        ViewBag.SelectedDepartment = selectedDepartment;
        ViewBag.CreateMode = createMode;
        ViewBag.SortBy = sortBy;
        ViewBag.Order = order;

        return View(departments);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string deptName)
    {
        var department = new DeptTable
        {
            DeptName = deptName,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _departmentRepository.CreateAsync(department);

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, string deptName)
    {
        var department = await _departmentRepository.GetByIdAsync(id);

        if (department == null)
        {
            return RedirectToAction("Index");
        }

        department.DeptName = deptName;
        department.UpdatedAt = DateTime.UtcNow;

        await _departmentRepository.UpdateAsync(department);

        return RedirectToAction("Index", new { selectedId = department.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _departmentRepository.DeleteAsync(id);

        return RedirectToAction("Index");
    }
}