using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Database;

public class Expense
{
    [Key]
    public int Id { get; set; }
    [ForeignKey(nameof(User))]
    public string UserId { get; set; }
    public IdentityUser? User { get; set; }
    [ForeignKey(nameof(Category))]
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    public long Amount { get; set; }
    public DateOnly Date { get; set; }
    public string? Note { get; set; }
    [Required]
    public string Currency { get; set; }
}