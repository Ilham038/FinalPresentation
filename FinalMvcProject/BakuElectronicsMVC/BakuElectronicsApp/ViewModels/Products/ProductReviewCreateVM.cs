using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductReviewCreateVM
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Rating is required.")]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Comment is required.")]
        [MaxLength(1000, ErrorMessage = "Comment can be maximum 1000 characters.")]
        public string Comment { get; set; } = null!;
    }
}
