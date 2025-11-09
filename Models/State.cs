using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class State
    {
        [Key]
        public int StateId { get; set; }
        public string? StateName { get; set; }
        public int CountryId { get; set; } // Foreign key to link to Country
    }
}