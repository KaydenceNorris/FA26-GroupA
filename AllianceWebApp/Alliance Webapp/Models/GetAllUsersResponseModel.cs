using System.ComponentModel.DataAnnotations;

namespace Alliance_Webapp.Models
{
    public class GetAllUserResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<UserModel> UserList { get; set; }
    }
}