namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductImageItemVM
    {
        public int Id { get; set; }
        public string ImagePath { get; set; } = null!;
        public bool IsMain { get; set; }
    }
}
