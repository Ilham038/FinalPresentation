using BakuElectronicsApp.Models;

namespace BakuElectronicsApp.ViewModels.Guarantees
{
    public class GuaranteePageDetailVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public DateTime CreateDate { get; set; }

        public IReadOnlyList<GuaranteeItemVM> Items { get; set; } = Array.Empty<GuaranteeItemVM>();
    }
}
