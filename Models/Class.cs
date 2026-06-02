namespace ProjectSMS.Models
{
    public class Class
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public List<Lecture> Lectures { get; set; } = new();
    }
}
