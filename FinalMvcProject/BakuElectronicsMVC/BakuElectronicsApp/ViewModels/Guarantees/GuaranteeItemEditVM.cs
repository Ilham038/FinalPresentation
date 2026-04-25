using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Guarantees
{
    public class GuaranteeItemEditVM
    {
        public int Id { get; set; }
        public int GuaranteePageId { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Content is required.")]
        public string Content { get; set; } = null!;

        [Range(1, int.MaxValue, ErrorMessage = "Order must be greater than 0.")]
        public int Order { get; set; }
    }
}
