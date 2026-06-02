using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectSMS.Models
{
    public class Lecture
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        [ForeignKey("Class")]
        public int ClassId { get; set; }
        public Class? Class { get; set; }
    }
}
