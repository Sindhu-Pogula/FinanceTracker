using System.ComponentModel.DataAnnotations;
public class User
{
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage = "Please enter a username.")]
    [MinLength(3, ErrorMessage = "Username must contain at least 3 characters.")]
    public string? Username { get; set; }
    [Required(ErrorMessage = "Please enter a password.")]
    [MinLength(6, ErrorMessage = "Password must contain at least 6 characters.")]
    public string? Password { get; set; }
}