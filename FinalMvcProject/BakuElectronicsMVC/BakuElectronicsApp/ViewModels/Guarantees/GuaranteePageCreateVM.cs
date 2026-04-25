using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Guarantees
{
    public class GuaranteePageCreateVM
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;
    }
}
