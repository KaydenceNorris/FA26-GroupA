using System.Net;
using System.Text;
using AllianceInventoryApi.API.Data;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using MimeKit;

namespace AllianceInventoryApi.Services
{
    public record SendResult(bool Sent, int ItemCount, string Message);

    // Finds the low-stock items and sends ONE email listing all of them.
    public class SendEmail
    {
        private readonly InventoryDbContext _context;
        private readonly EmailSettings _settings;

        public SendEmail(InventoryDbContext context, IOptions<EmailSettings> settings)
        {
            _context = context;
            _settings = settings.Value;
        }

        public async Task<SendResult> SendAsync()
        {
            if (!_settings.Enabled)
                // SendResult is just an internal message about the status of the email
                return new SendResult(false, 0, "Email is turned off (Email:Enabled is false).");

            if (string.IsNullOrWhiteSpace(_settings.Host) ||
                string.IsNullOrWhiteSpace(_settings.From) ||
                _settings.To.Count == 0)
                return new SendResult(false, 0, "Email settings are incomplete (Host, From and To are required).");

            // Selecting columns
            var lowItems = await _context.Item
                .Where(i => i.Item_Low_ALert_Number != null &&
                            (i.Item_Unit_Amount ?? 0) < i.Item_Low_ALert_Number)
                .OrderBy(i => i.Item_Name)
                .Select(i => new
                {
                    i.Item_Name,
                    i.Item_Serial_Number,
                    i.Item_Unit_Amount,
                    i.Item_Low_ALert_Number
                })
                .ToListAsync();

            // One email a day, and only when there is something to order.
            if (lowItems.Count == 0)
                return new SendResult(false, 0, "Nothing is low, so no email was sent.");
            // Nicely formating the email into a table
            var html = new StringBuilder();
            html.Append("<p>These items are below their alert number and may need to be reordered:</p>");
            html.Append("<table border='1' cellpadding='6' cellspacing='0' style='border-collapse:collapse'>");
            html.Append("<tr><th>Serial #</th><th>Item</th><th>In stock</th><th>Alert at</th></tr>");
            foreach (var item in lowItems)
            {
                html.Append("<tr>");
                html.Append($"<td>{item.Item_Serial_Number}</td>");
                html.Append($"<td>{WebUtility.HtmlEncode(item.Item_Name ?? "")}</td>");
                html.Append($"<td>{item.Item_Unit_Amount ?? 0}</td>");
                html.Append($"<td>{item.Item_Low_ALert_Number}</td>");
                html.Append("</tr>");
            }
            html.Append("</table>");

            var message = new MimeMessage();
            message.From.Add(MailboxAddress.Parse(_settings.From));
            foreach (var to in _settings.To)
                message.To.Add(MailboxAddress.Parse(to));
            message.Subject = $"Low stock alert: {lowItems.Count} item(s) need reordering";
            message.Body = new TextPart("html") { Text = html.ToString() };

            using var client = new SmtpClient();
            await client.ConnectAsync(
                _settings.Host,
                _settings.Port,
                _settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto);
               
            // If a username/password is needed it signs in here
            if (!string.IsNullOrWhiteSpace(_settings.Username))
                await client.AuthenticateAsync(_settings.Username, _settings.Password);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            return new SendResult(true, lowItems.Count, $"Email sent with {lowItems.Count} item(s).");
        }
    }
}