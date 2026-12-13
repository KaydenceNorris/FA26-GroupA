using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Model
{
    public class GetItemResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public Item? Item { get; set; }
    }
}
