using Database;

namespace YourFinancerMVC.Models;

public class PersonalStatsModel
{
    public List<CategoryStat> Categories { get; set; } = new();
    public class CategoryStat
    {
        public string CategoryName { get; set; }
        public long Amount { get; set; }
        public string Currency { get; set; }
    }
}