namespace PortfolioMvc.Models
{
    public class Experience
    {
        public int Id { get; set; }
        public string JobTitle { get; set; }
        public string Company { get; set; }
        public string Duration { get; set; }
        public string Description { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }
}
