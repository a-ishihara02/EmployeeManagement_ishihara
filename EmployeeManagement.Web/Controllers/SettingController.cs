using EmployeeManagementWeb.Infrastructures.Entities;
using EmployeeManagementWeb.Infrastructures.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementWeb.Controllers;

public class SettingController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly IEmployeeRepository _employeeRepository;

    public SettingController(
        IUserRepository userRepository,
        IEmployeeRepository employeeRepository)
    {
        _userRepository = userRepository;
        _employeeRepository = employeeRepository;
    }

    public async Task<IActionResult> Index(int? selectedId, bool createMode = false)
    {
        var users = await _userRepository.GetAllAsync();
        var employees = await _employeeRepository.GetAllAsync("employeeNo", "asc");

        var userList = users
            .Join(
                employees,
                user => user.EmployeeNo,
                emp => emp.EmployeeNo,
                (user, emp) => new UserSettingViewModel
                {
                    Id = user.Id,
                    Name = emp.Name,
                    DeptName = emp.Dept?.DeptName ?? "",
                    EmployeeNo = user.EmployeeNo,
                    Password = user.Password
                }
            )
            .OrderBy(u => u.EmployeeNo)
            .ToList();

        UserTable? selectedUser = null;

        if (selectedId != null)
        {
            selectedUser = await _userRepository.GetByIdAsync(selectedId.Value);
        }

        ViewBag.SelectedUser = selectedUser;
        ViewBag.CreateMode = createMode;
        ViewBag.Employees = employees;

        return View(userList);
    }

    [HttpPost]
    public async Task<IActionResult> Create(string employeeNo, string password)
    {
        var exists = await _userRepository.ExistsAsync(employeeNo);

        if (!exists)
        {
            var user = new UserTable
            {
                EmployeeNo = employeeNo,
                Password = password
            };

            await _userRepository.CreateAsync(user);
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> Update(int id, string employeeNo, string password)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
        {
            return RedirectToAction("Index");
        }

        user.EmployeeNo = employeeNo;
        user.Password = password;

        await _userRepository.UpdateAsync(user);

        return RedirectToAction("Index", new { selectedId = user.Id });
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _userRepository.DeleteAsync(id);

        return RedirectToAction("Index");
    }
}

public class UserSettingViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string DeptName { get; set; } = "";
    public string EmployeeNo { get; set; } = "";
    public string Password { get; set; } = "";
}