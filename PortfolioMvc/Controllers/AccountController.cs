using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioMvc.Data;
using PortfolioMvc.Models;
using PortfolioMvc.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace PortfolioMvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _loginManager;
        private readonly ApplicationDbContext _context;

        public AccountController(UserManager<User> userManager,
                                 SignInManager<User> signInManager,
                                 ApplicationDbContext context)
        {
            _userManager = userManager;
            _loginManager = signInManager;
            _context = context;
        }

        // GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserName = model.Email,
                    Email = model.Email,
                    Name = model.Name
                };

                var result = await _userManager.CreateAsync(user, model.Password);

                if (result.Succeeded)
                {
                    // Create Employee linked to AspNetUsers.Id
                    var employee = new Employee
                    {
                        UserId = user.Id,   // ✅ UserId same as AspNetUsers.Id
                        FullName = model.Name
                    };

                    _context.Employees.Add(employee);
                    await _context.SaveChangesAsync();

                    await _loginManager.SignInAsync(user, isPersistent: false);

                    // ✅ Pass UserId instead of Id
                    return RedirectToAction("Index", "Portfolio", new { id = employee.UserId });
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }
            return View(model);
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: Login
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var result = await _loginManager.PasswordSignInAsync(
                    model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    var user = await _userManager.FindByEmailAsync(model.Email);

                    // ✅ Match with Employee.UserId
                    var employee = _context.Employees.FirstOrDefault(e => e.UserId == user.Id);

                    if (employee != null)
                    {
                        return RedirectToAction("Index", "Portfolio", new { id = employee.UserId });
                    }

                    return RedirectToAction("Index", "Home");
                }

                ModelState.AddModelError("", "Invalid login attempt.");
            }

            return View(model);
        }

        // POST: Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _loginManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
