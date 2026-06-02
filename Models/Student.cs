using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectSMS.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Student Name is required")]
        public string Name { get; set; } = "";

        [ForeignKey("Class"), Required(ErrorMessage = "Class selection is required")]
        public int ClassId { get; set; }

        public Class? Class { get; set; }
    }
}
