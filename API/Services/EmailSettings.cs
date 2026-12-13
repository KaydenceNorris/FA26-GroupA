namespace AllianceInventoryApi.Services
{
    // This file acts as a template for the real appsetting. 
    public class EmailSettings
    {
        // For testing before implemtation
        public bool Enabled { get; set; } = false;

        public string Host { get; set; } = "";
        public int Port { get; set; } = 587;
        public bool UseStartTls { get; set; } = true;

        public string? Username { get; set; }

        // Keep this in user-secrets, NOT in appsettings.json:
        //   dotnet user-secrets set "Email:Password" "the-password"
        public string? Password { get; set; }

        public string From { get; set; } = "";
        public List<string> To { get; set; } = new();

        // Time of day to send, in the server's local time. "07:00" = 7 AM.
        public TimeSpan SendTime { get; set; } = new TimeSpan(7, 0, 0);
    }
}
