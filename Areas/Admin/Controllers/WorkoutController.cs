using FitnessPlannerMVC.Areas.Identity.Data;
using FitnessPlannerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlannerMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class WorkoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public WorkoutController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
     
        public async Task<IActionResult> Index()
        {
            var workouts = await _context.Workouts.Include(x=> x.Category).ToListAsync();
            return View(workouts);
        }

        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.WorkoutCategories, "Id", "Name");

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Workout model,IFormFile ImageFile)
        {

            var errors = ModelState.Values.SelectMany(v => v.Errors).ToList();
            if (errors.Count > 0)
            {
                foreach (var e in errors)
                {
                    Console.WriteLine("MODEL ERROR: " + e.ErrorMessage);
                }
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_context.WorkoutCategories, "Id", "Name");
                return View(model);
            }

           if(ImageFile != null)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/workouts");
                Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                model.ImagePath = "/uploads/workouts/" + fileName;
            }

           _context.Workouts.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Edit(int id)
        {
            var workouts = await _context.Workouts.FindAsync(id);
            if (workouts == null)
                return NotFound();
            ViewBag.Categories = _context.WorkoutCategories.ToList();
            return View(workouts);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Workout model,IFormFile? ImageFile)
        {
            if(!ModelState.IsValid)
            {
                ViewBag.Categories = _context.WorkoutCategories.ToList();
                return View(model);
            }

            var existing = await _context.Workouts.FindAsync(model.Id);

            if(existing == null) return NotFound();

            existing.Name = model.Name;
            existing.Description = model.Description;
            existing.Duration = model.Duration;
            existing.VideoUrl = model.VideoUrl;
            existing.CategoryId = model.CategoryId;

            if(ImageFile != null)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/workouts");
                Directory.CreateDirectory(uploadsFolder);

                string fileName = Guid.NewGuid() + Path.GetExtension(ImageFile.FileName);
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await ImageFile.CopyToAsync(stream);
                }

                existing.ImagePath = "/uploads/workouts/" + fileName;
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var workouts = await _context.Workouts.Include(x=>x.Category).FirstOrDefaultAsync(x => x.Id == id);
            if(workouts == null) return NotFound();

            return View(workouts);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var workout = await _context.Workouts.FindAsync(id);
            if (workout == null) return NotFound();

            _context.Workouts.Remove(workout);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
    }
}
