using System.Collections.Generic;
using System.Data.Entity;

namespace WebApplication1.Models
{
    public class UniversityContext : DbContext
    {
        // The name of the connectionString is passed into the constructor
        public UniversityContext()
            : base("UniversityContext")
        {
        }

        public DbSet<UniversityCampus> UniversityCampuses { get; set; }
        public DbSet<Student> Students { get; set; }
    }
}
