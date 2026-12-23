using System.ComponentModel.DataAnnotations;

namespace Database;

public class Category
{
    [Key]
    public int id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Description { get; set; }
}