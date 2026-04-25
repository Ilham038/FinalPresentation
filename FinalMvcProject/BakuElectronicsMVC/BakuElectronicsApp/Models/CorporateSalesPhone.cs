namespace BakuElectronicsApp.Models
{
    public class CorporateSalesPhone : BaseEntity
    {
        public string PhoneNumber { get; set; } = null!;
        public int CorporateSalesId { get; set; }
        public CorporateSales CorporateSales { get; set; } = null!;
    }
}
