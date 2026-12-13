using AllianceInventoryApi.API.Models;

namespace AllianceInventoryApi.Models
{
    public class GetSchoolResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public SchoolModel? school { get; set; }
    }
}
