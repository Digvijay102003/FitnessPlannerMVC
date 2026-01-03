using FitnessPlannerMVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlannerMVC.Controllers
{
    public class WorkoutController : Controller
    {
        private readonly ApplicationDbContext _context;

        public WorkoutController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.WorkoutCategories.ToListAsync();
            return View(categories);
        }

        public async Task<IActionResult> Category(int id)
        {
            var category = await _context.WorkoutCategories.Include(x => x.Workouts).FirstOrDefaultAsync(x => x.Id == id);

            if (category == null) { return NotFound(); }
            return View(category);
        }
    }
}
