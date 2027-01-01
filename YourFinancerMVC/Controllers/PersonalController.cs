using System.Security.Claims;
using Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourFinancerMVC.Data;
using YourFinancerMVC.Models;

namespace YourFinancerMVC.Controllers;

public class PersonalController : Controller
{
    private ApplicationDbContext _db;
    public PersonalController(ApplicationDbContext db)
    {
        _db = db;
    }
    [Route("/Personal")]
    [Authorize]
    public IActionResult Index()
    {
        // Достать данные текущего пользователя
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        
        var stats = _db.Expenses
                .Where(e => e.UserId == userId)
                .GroupBy(e => new { e.Category.Name, e.Currency })
                .Select(g => new PersonalStatsModel.CategoryStat {
                    CategoryName = g.Key.Name,
                    Amount = g.Sum(x => x.Amount),
                    Currency = g.Key.Currency
                })
                .ToList();
        return View("Personal", stats);
    }
}