namespace BakuElectronicsApp.ViewModels.Shops
{
    public class ShopMapPageVM
    {
        public string SelectedRegion { get; set; } = "all";
        public IReadOnlyList<ShopRegionVM> Regions { get; set; } = Array.Empty<ShopRegionVM>();
        public string MapUrl { get; set; } = null!;
    }
}
