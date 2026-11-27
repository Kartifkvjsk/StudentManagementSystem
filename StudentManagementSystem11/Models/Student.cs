using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem11.Models
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "RollNumber is required")]
        [Display(Name = "RollNumber")]
        public string RollNumber { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        [StringLength(100)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Course is required")]
        public string Course { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter a valid Email address")]
        public string Email { get; set; }

        [Phone(ErrorMessage = "Enter a valid Phone Number")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }
    }
}