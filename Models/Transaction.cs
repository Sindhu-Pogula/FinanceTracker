using FinanceTracker.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
public class Transaction
{
    [Key]
    public int Id { get; set; }
    public int UserId { get; set; }
    [Required(ErrorMessage = "Please enter a title.")]
    [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
    public string Title { get; set; } = string.Empty;
    [Required(ErrorMessage = "Please enter the amount.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }
    [Required(ErrorMessage = "Please select a transaction date.")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }
    [Required(ErrorMessage = "Please select a category.")]
    public int CategoryId { get; set; }  // Foreign key
    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }
    [NotMapped]
    public string? NewCategory { get; set; }
}