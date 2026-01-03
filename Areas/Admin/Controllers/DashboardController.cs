using FitnessPlannerMVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessPlannerMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class DashboardController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = _userManager.Users.ToList();
            int totalUsers = users.Count;
            int admins = 0;

            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    admins++;
            }

            int normalUsers = totalUsers - admins;

            int newUserThisMonth = users
                                   .Cast<ApplicationUser>()
                                   .Count(u => u.CreatedDate.Month == DateTime.UtcNow.Month &&
                                          u.CreatedDate.Year == DateTime.UtcNow.Year);

            ViewBag.TotalUsers = totalUsers;
            ViewBag.Admins = admins;
            ViewBag.NormalUsers = normalUsers;
            ViewBag.NewUserThisMonth = newUserThisMonth;


            return View();
        }
    }
}
