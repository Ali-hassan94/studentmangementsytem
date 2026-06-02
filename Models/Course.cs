using System.ComponentModel.DataAnnotations;

namespace ProjectSMS.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course Name is required")]
        public string Name { get; set; } = "";
    }
}
