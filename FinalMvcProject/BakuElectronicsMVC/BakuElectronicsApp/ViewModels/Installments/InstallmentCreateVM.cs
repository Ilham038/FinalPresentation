using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Installments
{
    public class InstallmentCreateVM
    {
        [Required(ErrorMessage = "Title is not can be empty.")]
        [MaxLength(200, ErrorMessage = "Title size max. have bean 200 simvoles.")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Input is not can be empty.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Required Image.")]
        public IFormFile Photo { get; set; }
    }
}
