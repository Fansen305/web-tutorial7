namespace WebApplication1.Models
{
    public class Student
    {
        public int ID { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        // Foreign key: Points to the Campus to which it belongs
        public int CampusId { get; set; }

        // Navigation attribute: Points to a UniversityCampus
        public virtual UniversityCampus Campus { get; set; }
    }
}
