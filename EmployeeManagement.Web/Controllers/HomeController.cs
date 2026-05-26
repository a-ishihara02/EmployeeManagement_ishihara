using EmployeeManagementWeb.Infrastructures;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeManagementWeb.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _context;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(string employeeNo, string password)
    {
        var user = await _context.UserTable
            .FirstOrDefaultAsync(u =>
                u.EmployeeNo == employeeNo &&
                u.Password == password);

        if (user == null)
        {
            ViewBag.Error = "社員番号またはパスワードが違います";
            return View();
        }

        return RedirectToAction("Index", "Employee");
    }
}