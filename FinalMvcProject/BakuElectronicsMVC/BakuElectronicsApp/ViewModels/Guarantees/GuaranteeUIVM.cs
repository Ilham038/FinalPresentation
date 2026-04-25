namespace BakuElectronicsApp.ViewModels.Guarantees
{
    public class GuaranteeUIVM
    {
        public string Title { get; set; } = null!;
        public IReadOnlyList<GuaranteeAccordionItemUIVM> Items { get; set; } = Array.Empty<GuaranteeAccordionItemUIVM>();
    }
}
