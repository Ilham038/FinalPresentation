using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Installments
{
    public class InstallmentEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is not can be empty.")]
        [MaxLength(200, ErrorMessage = "Title size max. have bean 200 simvoles.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Input is not can be empty.")]
        public string Description { get; set; }

        public string? ExistingImagePath { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
