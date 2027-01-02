using System.Security.Claims;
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
    public IActionResult Personal()
    {
        // Достать данные текущего пользователя
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var model = new PersonalStatsModel
        {
            Stats = _db.Expenses
                .Include(x => x.Category)
                .Where(e => e.UserId == userId)
                .GroupBy(e => new { e.Category.Name, e.Currency })
                .Select(g => new PersonalStatsModel.CategoryStat
                {
                    CategoryName = g.Key.Name,
                    Amount = g.Sum(x => x.Amount),
                    Currency = g.Key.Currency,
                })
                .ToList(),
            CategoryName = _db.Categories.Select(x => x.Name)
                .OrderBy(n => n)
                .ToList()
        };
        return View(model);
    }
    [Authorize]
    [HttpPost]
    public IActionResult Personal(PersonalStatsModel model)
    {
        return View();
    }
}