using BakuElectronicsApp.ViewModels.Categories;

namespace BakuElectronicsApp.ViewModels.Products
{
    public class ProductFilterVM
    {
        public int? CategoryId { get; set; }
        public int? SubCategoryId { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }

        public string? SearchText { get; set; }
        public string? Sort { get; set; }

        public bool? IsSpecialOffer { get; set; }
        public bool? IsPreOrder { get; set; }

        public int Page { get; set; } = 1;
        public int Take { get; set; } = 12;

        public IReadOnlyList<CategoryUIVM> Categories { get; set; } = [];
    }
}
