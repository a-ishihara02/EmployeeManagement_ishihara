using EmployeeManagementWeb.Infrastructures.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeManagementWeb.Controllers;

public class AuthController : Controller
{
    private readonly IUserRepository _userRepository;

    public AuthController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string employeeNo, string password)
    {
        var user = await _userRepository.LoginAsync(employeeNo, password);

        if (user == null)
        {
            ViewBag.Error = "社員番号またはパスワードが違います";
            return View();
        }

        return RedirectToAction("Index", "Employee");
    }
}