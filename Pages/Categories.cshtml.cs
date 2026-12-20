using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Database;

namespace YourFinancer.Pages
{
    public class CategoriesModel : PageModel
    {
        private readonly FinancerContext context;
        public CategoriesModel(FinancerContext context)
        {
            this.context = context;
        }
        public record CategoryItem(string Name, int Value);

        public List<string> Categories { get; set; }

        public void OnGet()
        {
            ViewData["Title"] = "YourFinancer - MainMenu";

            Categories = context.Categories
                .Select(c => c.Name)
                .ToList();
        }
    }
}
