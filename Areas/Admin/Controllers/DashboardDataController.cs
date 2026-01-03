using FitnessPlannerMVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlannerMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles="Admin")]
    [Route("Admin/[Controller]/[action]")]
    public class DashboardDataController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardDataController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> UserRoleChart()
        {
            var users = await _userManager.Users.ToListAsync();

            int admins = 0;
            int normalUsers = 0;

            foreach (var user in users)
            {
                if (await _userManager.IsInRoleAsync(user, "Admin"))
                    admins++;
                else
                    normalUsers++;
            }


            return Json(new
            {
                labels = new[] { "Admins", "Users" },
                values = new[] { admins, normalUsers }
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetMonthlyUsers()
        {
         
            var users = await _userManager.Users.ToListAsync();

            var monthlyCount = users
                .GroupBy(u => u.CreatedDate.Month)
                .Select(g => new
                {
                    Month = g.Key,
                    Count = g.Count()
                })
                .OrderBy(g => g.Month)
                .ToList();

            return Json(new
            {
                labels = monthlyCount.Select(x =>
                    System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(x.Month)
                ),
                datasets = new[]
                {
                    new {
                        label = "New Users",
                        data = monthlyCount.Select(x => x.Count)
                    }
                }
            });
        }
    
        [HttpGet]
        public async Task<IActionResult> GetUserGrowth()
        {
            var users = _userManager.Users
                 .OrderBy(u => u.CreatedDate)
                 .ToList();

            var monthlyGrowth = users
                .GroupBy(u => new { u.CreatedDate.Year, u.CreatedDate.Month })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Count = g.Count()
                })
                .OrderBy(g => g.Year)
                .ThenBy(g => g.Month)
                .ToList();

            int cumulative = 0;
            var labels = new List<string>();
            var values = new List<int>();

            foreach (var item in monthlyGrowth)
            {
                cumulative += item.Count;
                labels.Add($"{System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(item.Month)} {item.Year}");
                values.Add(cumulative);
            }

            return Json(new
            {
                labels = labels,
                datasets = new[]
                {
                    new {
                        label = "Total Users",
                        data = values
                    }
                }
            });
        }
    }
}
