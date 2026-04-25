namespace BakuElectronicsApp.Models
{
    public class Partner : BaseEntity
    {
        public string Logo { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Details { get; set; } = null!;
    }
}
