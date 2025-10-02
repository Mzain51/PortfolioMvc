using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortfolioMvc.Data;
using PortfolioMvc.Models;
using System.Threading.Tasks;

namespace PortfolioMvc.Controllers
{
    public class PortfolioController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PortfolioController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int id)
        {
           
            var employee = await _context.Employees
                .Include(e => e.Summary)
                .Include(e => e.Skills)
                .Include(e => e.Educations)
                .Include(e => e.Experiences)
                .Include(e => e.Projects)
                .FirstOrDefaultAsync(e => e.UserId  == id);

            if (employee == null)
                    
                return NotFound("No employee found in database");

            return View(employee);
        }
    }
}
