using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class UniversityCampus
    {
        public int ID { get; set; }

        public string Name { get; set; }

        // Navigation attribute: There are many Students (sets) under a Campus.）
        public virtual ICollection<Student> Students { get; set; }
    }
}
