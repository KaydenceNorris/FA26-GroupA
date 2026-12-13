using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Model
{
    public partial class LoginResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? AuthToken { get; set; }
        public UserModel? User { get; set; }
    }
}
