using System.Threading.Tasks;
using FitnessPlannerMVC.Areas.Identity.Data;
using FitnessPlannerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlannerMVC.Controllers
{
    [Authorize(Roles = "User")]
    public class UserWorkoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public UserWorkoutController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> MyRoutine()
        {
            var userId = _userManager.GetUserId(User);

            var routine = await _context.UserWorkouts
                                .Include(x=>x.Workout)
                                .ThenInclude(x=>x.Category)
                                .Where(x=>x.UserId==userId)
                                .OrderBy(x=>x.DayOfWeek)
                                .ToListAsync();


            return View(routine);
        }

        public async Task<IActionResult> Add(int workoutId)
        {
            var workout = await _context.Workouts.FindAsync(workoutId);
            if (workout == null)
            {
                return NotFound();
            }

            ViewBag.Workout = workout;
            ViewBag.Days = Enum.GetValues(typeof(DayOfWeek));

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(int workoutId,DayOfWeek dayOfWeek)
        {
            var userId = _userManager.GetUserId(User);

            bool alreadyAdded = await _context.UserWorkouts.AnyAsync(x=>
                                x.UserId ==  userId &&
                                x.WorkoutId==workoutId &&
                                x.DayOfWeek == dayOfWeek );

            if(alreadyAdded)
            {
                ModelState.AddModelError("", "Workout Already Added");
                ViewBag.Days = Enum.GetValues(typeof (DayOfWeek));

                return View();
            }

            var userWorkout = new UserWorkout
            {
                UserId = userId,
                WorkoutId = workoutId,
                DayOfWeek = dayOfWeek
            };

            _context.UserWorkouts.Add(userWorkout);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyRoutine");
        }

        [HttpPost]
        public async Task<IActionResult> MarkComplete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var workout = await _context.UserWorkouts
                .FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);

            if (workout == null)
                return NotFound();

            workout.IsCompleted = true;
            workout.CompletedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return RedirectToAction("MyRoutine");
        }

    }
}
