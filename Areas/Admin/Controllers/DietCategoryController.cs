using FitnessPlannerMVC.Areas.Identity.Data;
using FitnessPlannerMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FitnessPlannerMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")] 
    public class DietCategoryController : Controller
    {

        private readonly ApplicationDbContext _context;

        public DietCategoryController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.DietCategories.ToListAsync();
            return View(categories);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DietCategory model)
        {
            
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            _context.DietCategories.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Edit(int id)
        {
            var categories = await _context.DietCategories.FindAsync(id);
            if (categories == null)
            {
                return NotFound();
            }

            return View(categories);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(DietCategory model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var category = await _context.DietCategories.FindAsync(model.Id);
            if (category == null)
            {
                return NotFound();
            }

            category.Name = model.Name;
         
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.DietCategories.FindAsync(id);
            if (category == null)
                return NotFound();

            return View(category);
        }

      
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var category = await _context.DietCategories.FindAsync(id);
            if (category == null)
                return NotFound();

            _context.DietCategories.Remove(category);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }


}
