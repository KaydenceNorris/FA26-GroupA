using AllianceInventoryApi.API.Models;

namespace AllianceInventoryApi.Models
{
    public class GetUserResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public UserModel? User { get; set; }
    }
}
