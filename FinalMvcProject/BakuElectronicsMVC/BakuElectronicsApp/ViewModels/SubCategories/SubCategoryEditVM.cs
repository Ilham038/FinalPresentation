using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.SubCategories
{
    public class SubCategoryEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name can be maximum 100 characters.")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Category is required.")]
        public int CategoryId { get; set; }

        public IEnumerable<SelectListItem> Categories { get; set; } = [];
    }
}
