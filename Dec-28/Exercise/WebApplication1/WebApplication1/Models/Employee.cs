using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Employee
    {


            [Range(1, 9999)]
            public int Id { get; set; }

            [Required]
            [StringLength(50, MinimumLength = 3)]
            public string Name { get; set; }

            [Required]
            [EmailAddress]
            public string Email { get; set; }

            [Required]
            public string Department { get; set; }

            [Range(0, 40)]
            public int Experience { get; set; }

            [Range(15000, 500000)]
            public decimal Salary { get; set; }
        }
    }

