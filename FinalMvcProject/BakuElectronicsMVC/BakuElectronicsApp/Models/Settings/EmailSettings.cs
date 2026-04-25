namespace BakuElectronicsApp.Models.Settings
{
    public class EmailSettings
    {
        public string FromName { get; set; } = null!;
        public string FromEmail { get; set; } = null!;
        public string SmtpHost { get; set; } = null!;
        public int SmtpPort { get; set; }
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public bool UseSsl { get; set; }
    }
}
