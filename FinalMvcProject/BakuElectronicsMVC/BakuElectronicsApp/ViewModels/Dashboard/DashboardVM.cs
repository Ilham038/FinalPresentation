namespace BakuElectronicsApp.ViewModels.Dashboard
{
    public class DashboardVM
    {
        public string FullName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int UserCount { get; set; }
        public int ProductCount { get; set; }
        public int CategoryCount { get; set; }
        public int OrderCount { get; set; }
    }
}
