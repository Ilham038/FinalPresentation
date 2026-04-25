namespace BakuElectronicsApp.Models
{
    public class Brand : BaseEntity
    {
        public string LogoPath { get; set; } = null!;
        public string? Name { get; set; }
    }
}
