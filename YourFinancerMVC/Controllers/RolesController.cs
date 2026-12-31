using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using YourFinancerMVC.Models;

namespace YourFinancerMVC.Controllers;

[Authorize(Roles = "Admin")]
public class RolesController : Controller
{
    private const string AdminRole = "Admin";
    private const string UserRole = "User";
    
    private readonly RoleManager<IdentityRole> roleManager;
    private readonly UserManager<IdentityUser> userManager;

    public RolesController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
    {
        this.roleManager = roleManager;
        this.userManager = userManager;
    }
    [Route("/Roles")]
    public async Task<IActionResult> Index()
    {
        // Получение всего списка пользователей
        var users = await userManager.Users.ToListAsync();
        // Создание списка с ролями
        List<UserRolesViewModel> roles = new List<UserRolesViewModel>();
        // Заполнение списка с пользователями и их ролями
        foreach (var user in users)
        {
            var userRoles = await userManager.GetRolesAsync(user);
            roles.Add(new UserRolesViewModel
            {
                UserId = user.Id,
                Email = user.Email,
                List = userRoles.ToArray()
            });
        }
        return View(roles);
    }
}