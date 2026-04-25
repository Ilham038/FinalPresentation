namespace BakuElectronicsApp.ViewModels.Shops
{
    public class ShopsPageVM
    {
        public string SelectedRegion { get; set; } = "all";
        public IReadOnlyList<ShopRegionVM> Regions { get; set; } = Array.Empty<ShopRegionVM>();
        public IReadOnlyList<ShopUIVM> Shops { get; set; } = Array.Empty<ShopUIVM>();
    }
}
