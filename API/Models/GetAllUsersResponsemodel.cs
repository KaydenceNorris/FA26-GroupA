namespace AllianceInventoryApi.Models
{
    public class GetAllUsersResponsemodel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<UserModel?> UserList { get; set; }
    }
}
