using Microsoft.AspNetCore.Identity;

namespace PortfolioMvc.Models
{
    public class Employee
    {
        public int Id { get; set; }
    
        public int UserId { get; set; }  // SAME as AspNetUsers.Id

        public User  User { get; set; }  // Navigation

  
        public string FullName { get; set; }
        public Summary Summary { get; set; }

        // Relationships
        public ICollection<Skill> Skills { get; set; }
        public ICollection<Education> Educations { get; set; }
        public ICollection<Experience> Experiences { get; set; }
        public ICollection<Project> Projects { get; set; }

    }
}
