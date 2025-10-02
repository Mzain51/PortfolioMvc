using Microsoft.AspNetCore.Identity;
using PortfolioMvc.Models;

public class User : IdentityUser<int>
{
    public string Name { get; set; }
    public Employee Employee { get; set; }  // Navigation property to Employee
    // No Email, Password, ConfirmPassword here!
}
