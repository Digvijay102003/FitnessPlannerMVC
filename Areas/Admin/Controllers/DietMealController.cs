using System.Threading.Tasks;
using FitnessPlannerMVC.Areas.Identity.Data;
using FitnessPlannerMVC.Models;
using FitnessPlannerMVC.Models.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlannerMVC.Areas.Admin.Controllers
{
    [Authorize(Roles ="Admin")]
    [Area("Admin")]
    public class DietMealController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DietMealController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var meals = await _context.DietMeals.Include(x => x.Category).ToListAsync();
            return View(meals);
        }
        
        public IActionResult Create()
        {
            ViewBag.Categories = new SelectList(_context.DietCategories, "Id", "Name");
            ViewBag.MealTypes = new SelectList(Enum.GetValues(typeof(MealType)));

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(DietMeal model)
        {

            if(!ModelState.IsValid)
            {
                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        Console.WriteLine($"FIELD: {entry.Key} - ERROR: {error.ErrorMessage}");
                    }
                }
                ViewBag.Categories = new SelectList(_context.DietCategories, "Id", "Name");
                ViewBag.MealTypes = new SelectList(Enum.GetValues(typeof(MealType)));
                return View(model);
            }

            _context.DietMeals.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
            
        {
            var meal = await _context.DietMeals.FindAsync(id);
            if (meal == null)
                return NotFound();

            ViewBag.Categories = new SelectList(_context.DietCategories, "Id", "Name");
            ViewBag.MealTypes = new SelectList(Enum.GetValues(typeof(MealType)));

            return View(meal);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(DietMeal model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = new SelectList(_context.DietCategories, "Id", "Name");
                ViewBag.MealTypes = new SelectList(Enum.GetValues(typeof(MealType)));
                return View(model);
            }

            _context.DietMeals.Update(model);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(int id)
        {
            var meals = await _context.DietMeals.Include(x => x.Category).FirstOrDefaultAsync(x=>x.Id == id);
            if (meals == null) return NotFound();

            return View(meals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var meal = await _context.DietMeals.FindAsync(id);
            if (meal == null) return NotFound();

            _context.DietMeals.Remove(meal);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

    }
}
