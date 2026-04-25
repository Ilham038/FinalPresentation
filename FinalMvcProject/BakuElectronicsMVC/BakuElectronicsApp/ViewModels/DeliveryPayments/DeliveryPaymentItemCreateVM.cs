using BakuElectronicsApp.Helpers.Constants;
using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.DeliveryPayments
{
    public class DeliveryPaymentItemCreateVM
    {
        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Image is required.")]
        public IFormFile Photo { get; set; } = null!;

        [Required(ErrorMessage = "Tab is required.")]
        public DeliveryPaymentTab Tab { get; set; }

        public bool IsImageLeft { get; set; }
        public bool ShowReadMore { get; set; }

        public string? LinkText { get; set; }
        public string? LinkUrl { get; set; }
    }
}
