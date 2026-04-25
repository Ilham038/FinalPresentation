using System.ComponentModel.DataAnnotations;

namespace BakuElectronicsApp.Models
{
    public class Subscriber : BaseEntity
    {
        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = null!;
    }
}
