namespace AllianceInventoryApi.Models
{
    public class GetAllSchoolResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<SchoolModel> Schools { get; set; } = new List<SchoolModel>();
    }
}
