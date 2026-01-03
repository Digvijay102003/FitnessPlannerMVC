using System.ComponentModel.DataAnnotations;

namespace FitnessPlannerMVC.Areas.Admin.Models
{
    public class EditUserViewModel
    {
        public string Id { get; set; }
        [Required]
        public string UserName { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }

        public string? PhoneNumber { get; set; }
      
        [DataType(DataType.Password)]
        public string? NewPassword { get; set; }
    }
}
