namespace BakuElectronicsApp.ViewModels.Sliders
{
    public class SliderEditVM
    {
        public int Id { get; set; }
        public string ExistingImage { get; set; }
        public IFormFile? Photo { get; set; }
    }
}
