using EmployeeManagementWeb.Infrastructures.Entities;
using EmployeeManagementWeb.Infrastructures.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementWeb.Controllers;

public class EmployeeController : Controller
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IDepartmentRepository _departmentRepository;

    public EmployeeController(
        IEmployeeRepository employeeRepository,
        IDepartmentRepository departmentRepository)
    {
        _employeeRepository = employeeRepository;
        _departmentRepository = departmentRepository;
    }

    public async Task<IActionResult> Index(
        int? selectedId,
        bool createMode = false,
        string sortBy = "employeeNo",
        string order = "asc")
    {
        var employees = await _employeeRepository.GetAllAsync(sortBy, order);

        EmpTable? selectedEmployee = null;

        if (selectedId != null)
        {
            selectedEmployee = await _employeeRepository.GetByIdAsync(selectedId.Value);
        }

        ViewBag.SelectedEmployee = selectedEmployee;
        ViewBag.CreateMode = createMode;
        ViewBag.Departments = await _departmentRepository.GetAllAsync("id", "asc");
        ViewBag.SortBy = sortBy;
        ViewBag.Order = order;

        return View(employees);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        string employeeNo,
        string name,
        int gender,
        DateOnly birth,
        string email,
        DateOnly hireDate,
        int deptId,
        int position,
        int status)
    {
        var employee = new EmpTable
        {
            EmployeeNo = employeeNo,
            Name = name,
            Gender = gender,
            Birth = birth,
            Email = email,
            HireDate = hireDate,
            DeptId = deptId,
            Position = position,
            Status = status,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _employeeRepository.CreateAsync(employee);

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(
        int id,
        string employeeNo,
        string name,
        int gender,
        DateOnly birth,
        string email,
        DateOnly hireDate,
        int deptId,
        int position,
        int status)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);

        if (employee == null)
        {
            return RedirectToAction("Index");
        }

        employee.EmployeeNo = employeeNo;
        employee.Name = name;
        employee.Gender = gender;
        employee.Birth = birth;
        employee.Email = email;
        employee.HireDate = hireDate;
        employee.DeptId = deptId;
        employee.Position = position;
        employee.Status = status;
        employee.UpdatedAt = DateTime.UtcNow;

        await _employeeRepository.UpdateAsync(employee);

        return RedirectToAction("Index", new { selectedId = employee.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _employeeRepository.DeleteAsync(id);

        return RedirectToAction("Index");
    }
}