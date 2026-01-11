using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace Student_Management.Models
{
    public class Student
    {
        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [RegularExpression(@".+@gmail\.com$", ErrorMessage = "Email must be a Gmail address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Roll Number is required")]
        [Display(Name = "Roll No")]
        [RegularExpression(@"^11500222\d{3}$",
            ErrorMessage = "Roll No must be in format 11500222XXX")]
        public string Roll_No { get; set; }

        [Required(ErrorMessage = "Marks are required")]
        [Range(0, 80, ErrorMessage = "Marks must be between 0 and 80")]
        public int Marks { get; set; }
    }
}
