namespace PortfolioMvc.Models
{
    public class Skill
    {
        public int Id { get; set; }
        public string Name { get; set; }

        // Foreign Key
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
