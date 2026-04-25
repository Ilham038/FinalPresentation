namespace BakuElectronicsApp.Models
{
    public class CorporateSalesEmail : BaseEntity
    {
        public string Email { get; set; } = null!;
        public int CorporateSalesId { get; set; }
        public CorporateSales CorporateSales { get; set; } = null!;
    }
}
