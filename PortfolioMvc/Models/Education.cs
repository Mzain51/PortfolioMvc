namespace PortfolioMvc.Models
{
    public class Education
    {
        public int Id { get; set; }
        public string Degree { get; set; }
        public string Institution { get; set; }
        public int Year { get; set; }

        public int EmployeeId { get; set; }
        public Employee Employee { get; set; }
    }

}
