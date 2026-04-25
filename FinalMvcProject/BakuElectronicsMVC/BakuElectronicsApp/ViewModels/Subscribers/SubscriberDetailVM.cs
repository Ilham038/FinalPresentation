namespace BakuElectronicsApp.ViewModels.Subscribers
{
    public class SubscriberDetailVM
    {
        public int Id { get; set; }
        public string Email { get; set; } = null!;
        public DateTime CreateDate { get; set; }
    }
}
