using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.DeliveryPayments
{
    public class DeliveryPaymentPageEditVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        public string Title { get; set; } = null!;
    }
}
