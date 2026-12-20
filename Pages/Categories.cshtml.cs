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

        public List<CategoryItem> Categories { get; set; } = new();

        public void OnGet()
        {
            ViewData["Title"] = "YourFinancer - MainMenu";

            Categories = context.Categories
                .Select(c => c.Name)
                .ToList()
                .Select(name => new CategoryItem(name, Random.Shared.Next(1, 11))) 
                .ToList();
        }
    }
}
