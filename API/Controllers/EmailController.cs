using AllianceInventoryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AllianceInventoryApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly SendEmail _sender;

        public EmailController(SendEmail sender)
        {
            _sender = sender;
        }

        // Lets an admin trigger the daily email on demand (for testing / demos).
        [Authorize(Roles = "Admin")]
        [HttpPost("SendLowStockNow", Name = "SendLowStockNow")]
        public async Task<IActionResult> SendLowStockNow()
        {
            try
            {
                var result = await _sender.SendAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("SendLowStockNow --- " + ex.Message);
                return StatusCode(500, new SendResult(false, 0, "Sending failed: " + ex.Message));
            }
        }
    }
}