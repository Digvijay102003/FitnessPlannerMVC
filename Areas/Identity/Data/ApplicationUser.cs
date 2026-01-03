using Microsoft.AspNetCore.Identity;

namespace FitnessPlannerMVC.Areas.Identity.Data
{
    public class ApplicationUser : IdentityUser
    {
        public DateTime CreatedDate { get; set; }
    }
}
