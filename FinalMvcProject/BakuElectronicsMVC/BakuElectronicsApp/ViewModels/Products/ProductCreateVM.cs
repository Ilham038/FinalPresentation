using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductCreateVM
    {
        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(200, ErrorMessage = "Name can be maximum 200 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Price is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be greater than 0.")]
        public decimal Price { get; set; }

        public decimal? OldPrice { get; set; }

        [Required(ErrorMessage = "Stock quantity is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity cannot be negative.")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Subcategory is required.")]
        public int SubCategoryId { get; set; }

        public bool IsBestSeller { get; set; }
        public bool IsSpecialOffer { get; set; }
        public bool IsPreOrder { get; set; }
        public bool IsPublished { get; set; } = true;

        [Required(ErrorMessage = "Main image is required.")]
        public IFormFile MainPhoto { get; set; } = null!;

        public List<IFormFile>? AdditionalPhotos { get; set; }

        public List<ProductSpecificationItemVM> Specifications { get; set; } = [];

        public IEnumerable<SelectListItem> Categories { get; set; } = [];
        public IEnumerable<SelectListItem> SubCategories { get; set; } = [];
    }
}
