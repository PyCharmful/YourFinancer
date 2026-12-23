using System.ComponentModel.DataAnnotations;

namespace Database;

public class User
{
    [Key]
    [MaxLength(50)]
    public int Id { get; set; }
    [Required]
    [MaxLength(50)]
    public string Email { get; set; }
    [Required]
    public string PasswordHash { get; set; }
    [Required]
    [StringLength(3)]
    public string DefaultCurrency { get; set; }
    [Required]
    public DateTime DateCreated { get; set; }
}