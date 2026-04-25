namespace BakuElectronicsApp.ViewModels.InfoCards
{
    public class InfoCardDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string IconPath { get; set; } = null!;
        public string Url { get; set; } = null!;
    }
}
