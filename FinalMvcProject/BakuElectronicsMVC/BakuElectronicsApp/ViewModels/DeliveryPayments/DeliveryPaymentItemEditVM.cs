using BakuElectronicsApp.Helpers.Constants;
using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.DeliveryPayments
{
    public class DeliveryPaymentItemEditVM
    {
        public int Id { get; set; }

        public string? ExistingImage { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;

        public IFormFile? Photo { get; set; }

        [Required(ErrorMessage = "Tab is required.")]
        public DeliveryPaymentTab Tab { get; set; }

        public bool IsImageLeft { get; set; }
        public bool ShowReadMore { get; set; }

        public string? LinkText { get; set; }
        public string? LinkUrl { get; set; }
    }
}
