using System.Threading.Tasks;
using FitnessPlannerMVC.Areas.Admin.Models;
using FitnessPlannerMVC.Areas.Identity.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessPlannerMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public UsersController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public  IActionResult Index(string searchterm = "", int page = 1)
        {
            int pageSize = 5;

            var usersQuery = _userManager.Users.AsQueryable();

            if(!string.IsNullOrEmpty(searchterm))
            {
                usersQuery = usersQuery.Where(u => u.UserName.Contains(searchterm) || u.Email.Contains(searchterm));

            }

            var totalUsers = usersQuery.Count();
            var totalPages = (int)Math.Ceiling(totalUsers / (double)pageSize);

            var users = usersQuery
                        .OrderBy(u => u.UserName)
                        .Skip((page - 1) * pageSize).
                        Take(pageSize).
                        ToList();

            var viewModel = new UserListViewModel
            {
                Users = users,
                SearchTerm = searchterm,
                TotalPages = totalPages,
                CurrentPage = page,
               
            };
            return View(viewModel);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var newUser = new ApplicationUser
            {
                UserName = model.UserName,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                EmailConfirmed = true,

            }; 

            var result = await _userManager.CreateAsync(newUser,model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(newUser, "User");
                return RedirectToAction("Index");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber
            };
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _userManager.FindByIdAsync(model.Id);

            if (user == null)
            {
                return NotFound();
            }

            user.UserName = model.UserName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;

            var updateResult = await _userManager.UpdateAsync(user);

            if (!updateResult.Succeeded)
            {
                foreach(var error in updateResult.Errors)
                    ModelState.AddModelError("",error.Description);

                return View(model);

            }

            if(!string.IsNullOrEmpty(model.NewPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                var resetResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);

                if (!resetResult.Succeeded)
                {
                    foreach (var error in resetResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    return View(model);
                }
            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Delete(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
                return NotFound();

            var loggedInUser =  _userManager.GetUserId(User);

            if(user.Id == loggedInUser)
            {
                TempData["error"] = "Sorry, You cannot delete your own account!";
                return RedirectToAction("Index");
            }
            var result = await _userManager.DeleteAsync(user);

            if(!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError("", error.Description);

                return View("Delete", user);
            }
            return RedirectToAction("Index");
        }
   }
}
