using Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace YourFinancer.Pages
{
    public class CategoriesModel : PageModel
    {
        private readonly FinancerContext context;
        public CategoriesModel(FinancerContext context)
        {
            this.context = context;
        }
        public Dictionary<string, long> Expenses { get; set; }

        public void OnGet()
        {
            ViewData["Title"] = "YourFinancer - MainMenu";
            Expenses = context.Expenses
                .Include(p => p.Category)
                .GroupBy(x => x.Category.Name)
                .ToDictionary(g => g.Key, 
                    g => g.Sum(x => x.Amount));
        }
    }
}
