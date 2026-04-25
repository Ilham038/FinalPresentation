using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Guarantees
{
    public class GuaranteePageEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;
    }
}
