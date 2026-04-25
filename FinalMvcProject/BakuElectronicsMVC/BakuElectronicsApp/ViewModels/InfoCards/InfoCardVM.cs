namespace BakuElectronicsApp.ViewModels.InfoCards
{
    public class InfoCardVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string IconPath { get; set; } = null!;
        public string Url { get; set; } = null!;
    }
}
