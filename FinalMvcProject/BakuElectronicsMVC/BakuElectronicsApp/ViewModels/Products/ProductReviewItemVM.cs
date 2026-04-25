namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductReviewItemVM
    {
        public string UserFullName { get; set; } = null!;
        public int Rating { get; set; }
        public string Comment { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
