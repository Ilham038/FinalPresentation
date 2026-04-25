namespace BakuElectronicsApp.Models
{
    public class InfoCard :  BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string IconPath { get; set; }
        public string Url { get; set; }
    }
}
