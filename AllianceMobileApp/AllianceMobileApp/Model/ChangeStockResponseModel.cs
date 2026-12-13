using System;
using System.Collections.Generic;
using System.Text;

namespace AllianceMobileApp.Model
{
    public class ChangeStockResponseModel
    {
        public bool Status { get; set; }
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? userEmail { get; set; } = string.Empty;
        public Item? Item { get; set; }
    }
}
