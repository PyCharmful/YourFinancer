using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Database;

public class Expense
{
    [Key]
    public int Id { get; set; }
    [ForeignKey(nameof(User))]
    public int UserId { get; set; }
    public User? User { get; set; }
    [ForeignKey(nameof(Database.Category))]
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public long Amount { get; set; }
    public DateOnly Date { get; set; }
    public string? Note { get; set; }
}