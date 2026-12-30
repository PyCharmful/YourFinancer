using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace YourFinancerMVC.Controllers;

public class RolesController : Controller
{
    private string AdminRole = "Admin";
    private string UserRole = "User";
    
    private readonly RoleManager<IdentityRole> roleManager;
    private readonly UserManager<IdentityUser> userManager;

    public RolesController(RoleManager<IdentityRole> roleManager, UserManager<IdentityUser> userManager)
    {
        this.roleManager = roleManager;
        this.userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        if (!(await roleManager.RoleExistsAsync(AdminRole)))
        {
            await roleManager.CreateAsync(new IdentityRole(AdminRole));
        }
        if (!(await roleManager.RoleExistsAsync(UserRole)))
        {
            await roleManager.CreateAsync(new IdentityRole(UserRole));
        }
        
        return Redirect("/");
    }
}