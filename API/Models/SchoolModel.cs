using System.ComponentModel.DataAnnotations;

namespace AllianceInventoryApi.Models
{
    public class SchoolModel
    {
        [Key]
        public int School_Id { get; set; }
        public string? School_Name { get; set; }
        public bool isActive { get; set; } = true;
    }
}
