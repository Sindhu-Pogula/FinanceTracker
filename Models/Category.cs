using System.ComponentModel.DataAnnotations;
namespace FinanceTracker.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;
        public int UserId { get; internal set; }
    }
}
