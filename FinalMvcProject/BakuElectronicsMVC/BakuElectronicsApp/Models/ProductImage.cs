namespace BakuElectronicsApp.Models
{
    public class ProductImage : BaseEntity
    {
        public string ImagePath { get; set; } = null!;
        public bool IsMain { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; } = null!;
    }
}
