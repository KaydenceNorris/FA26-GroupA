using System.ComponentModel.DataAnnotations;

namespace AllianceInventoryApi.API.Models;

public class Edits
{

    public class Edit
    {
        public string ItemName { get; set; }
        public decimal ItemUnitAmount { get; set; }
        public string ItemImage { get; set; }
        public string ItemDesc { get; set; }
        public DateTime? ItemPurchaseDate { get; set; }
        public DateTime? ItemServiceDate { get; set; }
        public string ItemSerialNumber { get; set; }
        public string ItemNotes { get; set; }
    }
}