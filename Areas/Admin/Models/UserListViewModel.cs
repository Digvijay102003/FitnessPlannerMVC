using Microsoft.AspNetCore.Identity;

namespace FitnessPlannerMVC.Areas.Admin.Models
{
    public class UserListViewModel
    {
        public IEnumerable<IdentityUser> Users { get; set; }

        public string SearchTerm { get; set; }

        public int CurrentPage { get; set; }

        public int TotalPages { get; set; }
    }
}
