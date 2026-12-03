using System.ComponentModel.DataAnnotations;

namespace FoodHub.ViewModels;

public class ReviewFormViewModel
{
    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    [Required(ErrorMessage = "Please enter your name.")]
    [StringLength(60, ErrorMessage = "Name can't be longer than 60 characters.")]
    [Display(Name = "Your name")]
    public string CustomerName { get; set; } = string.Empty;

    [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
    public int Rating { get; set; }

    [StringLength(500, ErrorMessage = "Comment can't be longer than 500 characters.")]
    public string? Comment { get; set; }
}
