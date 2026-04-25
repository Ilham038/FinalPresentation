namespace BakuElectronicsApp.Services.Interfaces
{
    public interface IPaymentService
    {
        Task<string> CreateCheckoutSessionAsync(int orderId);
        Task MarkOrderAsPaidAsync(int orderId);
        Task HandleWebhookAsync(string json, string signatureHeader);
    }
}
