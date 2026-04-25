namespace BakuElectronicsApp.Models
{
    public class GuaranteePage : BaseEntity
    {
        public string Title { get; set; }
        public ICollection<GuaranteeItem> Items { get; set; } = new List<GuaranteeItem>();
    }
}
