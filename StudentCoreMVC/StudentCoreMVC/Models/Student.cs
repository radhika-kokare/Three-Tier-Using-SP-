using System.ComponentModel.DataAnnotations;

namespace StudentCoreMVC.Models
{
    public class Student
    {

        
            [Key]  // Primary Key
            public int Id { get; set; }

            [Required(ErrorMessage = "Name is required")]
            [StringLength(50)]
            public string? Name { get; set; }

            [Required(ErrorMessage = "Email is required")]
            [EmailAddress]
        public string? Email { get; set; }

            [Required(ErrorMessage = "City is required")]
            public string? City { get; set; }

            [DataType(DataType.Date)]
            [Display(Name = "Date of Birth")]
            public DateTime? Dob { get; set; }

            [Range(1, 100, ErrorMessage = "Age must be between 1 and 100")]
            public int Age { get; set; }
        }
    }



