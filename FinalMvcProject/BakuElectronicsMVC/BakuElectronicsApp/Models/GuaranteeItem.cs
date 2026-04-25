namespace BakuElectronicsApp.Models
{
    public class GuaranteeItem : BaseEntity
    {
        public int GuaranteePageId { get; set; }
        public GuaranteePage GuaranteePage { get; set; }

        public string Title { get; set; } = null!;
        public string Content { get; set; } = null!;
        public int Order { get; set; }
    }
}
