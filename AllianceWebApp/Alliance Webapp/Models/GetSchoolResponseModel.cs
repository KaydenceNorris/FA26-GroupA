namespace Alliance_Webapp.Models
{
    public class GetSchoolResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public SchoolModel School { get; set; }
    }
}

