using System.ComponentModel.DataAnnotations;

namespace Database;

public class Category
{
    [Key]
    public int Id { get; set; }
    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    [Required, MaxLength(300)]
    public string Description { get; set; }
}