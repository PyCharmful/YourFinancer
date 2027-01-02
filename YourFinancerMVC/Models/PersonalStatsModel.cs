namespace YourFinancerMVC.Models;

public class PersonalStatsModel
{
    public List<string> CategoryName { get; set; }
    public List<CategoryStat> Stats { get; set; }
    public class CategoryStat
    {
        public string CategoryName { get; set; }
        public long Amount { get; set; }
        public string Currency { get; set; }
    }
}