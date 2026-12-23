using Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace YourFinancer.Pages
{
    public class CategoriesModel : PageModel
    {
        private readonly FinancerContext context;
        public CategoriesModel(FinancerContext context)
        {
            this.context = context;
        }
        [BindProperty] // Упрощаем связь HTML - элемента с базой данных
        public Expense? Expense { get; set; }

        public IActionResult OnPost()
        {
            if ((Expense is not null) && ModelState.IsValid)
            {
                context.Expenses.Add(Expense);
                context.SaveChanges();
                return RedirectToPage("/categories");
            }
            else
            {
                ModelState.AddModelError("", "Пользователь или категория не найдены.");
                return Page();
            }
        }
        public Dictionary<string, long> Expenses { get; set; }
        public string CurrentValue { get; set; }
        public void OnGet()
        {
            ViewData["Title"] = "YourFinancer - MainMenu";
            Expenses = context.Expenses
                .Include(p => p.Category)
                .GroupBy(x => x.Category.Name)
                .ToDictionary(g => g.Key, 
                    g => g.Sum(x => x.Amount));
            CurrentValue = context.Expenses
                .Include(x => x.User)
                .Where(x => x.User.Id == 1)
                .Select(x => x.User.DefaultCurrency)
                .FirstOrDefault();
        }
    }
}
