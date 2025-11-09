using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class City
    {
        [Key]
        public int CityId { get; set; }
        public string? CityName { get; set; }
        public int StateId { get; set; } // Foreign key to link to State
    }
}