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
    private ApplicationDbContext db;
    public PersonalController(ApplicationDbContext db)
    {
        this.db = db;
    }
    [Route("/Personal")]
    [Authorize]
    public IActionResult Index()
    {
        PersonalStatsModel personalStats = new PersonalStatsModel();
        // Достать данные текущего пользователя
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var Expenses = db.Expenses.Where(x => x.UserId == userId).ToList();
        
        return View("Personal", Expenses);
    }
}