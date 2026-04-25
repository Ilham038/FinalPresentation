using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.ViewModels.Subscribers
{
    public class SubscriberMailSendVM
    {
        [Required(ErrorMessage = "Subject is required.")]
        [MaxLength(200, ErrorMessage = "Subject cannot exceed 200 characters.")]
        public string Subject { get; set; } = null!;

        [Required(ErrorMessage = "Message is required.")]
        public string Message { get; set; } = null!;
    }
}
