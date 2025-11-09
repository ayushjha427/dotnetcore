using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string? Name { get; set; }
        public string? Mobile { get; set; }
        
        // Foreign Keys
        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int CityId { get; set; }
    }
}