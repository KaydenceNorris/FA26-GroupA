using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace AllianceMobileApp.Model
{
    public partial class UserModel
    {
        [JsonPropertyName("User_id")]
        public int User_id { get; set; }
        [JsonPropertyName("User_Email")]
        public string User_Email { get; set; }
        [JsonPropertyName("User_Password")]
        public string User_Password { get; set; }
        [JsonPropertyName("User_Role")]
        public string User_Role { get; set; }
    }
}
