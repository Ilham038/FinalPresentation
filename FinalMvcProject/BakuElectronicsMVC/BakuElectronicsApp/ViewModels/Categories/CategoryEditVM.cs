using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Categories
{
    public class CategoryEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [MaxLength(100, ErrorMessage = "Name can be maximum 100 characters.")]
        public string Name { get; set; } = null!;

        [MaxLength(250, ErrorMessage = "Icon can be maximum 250 characters.")]
        public string? Icon { get; set; }
    }
}
