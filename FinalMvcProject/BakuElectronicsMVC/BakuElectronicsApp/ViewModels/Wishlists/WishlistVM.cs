using BakuElectronicsApp.ViewModels.Products;

namespace BakuElectronicsApp.ViewModels.Wishlists
{
    public class WishlistVM
    {
        public IReadOnlyList<ProductCardVM> Items { get; set; } = [];
        public bool IsEmpty => !Items.Any();
    }
}
