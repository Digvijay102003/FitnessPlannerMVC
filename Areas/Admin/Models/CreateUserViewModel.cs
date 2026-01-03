using System.ComponentModel.DataAnnotations;

namespace FitnessPlannerMVC.Areas.Admin.Models
{
    public class CreateUserViewModel
    {
        [Required]
        public string UserName { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
      
        public string PhoneNumber { get; set; }
        [Required,DataType(DataType.Password)]
        public string Password { get; set; }
        [Required, DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }
    }
}
