using System.ComponentModel.DataAnnotations;

namespace FitnessPlannerMVC.Models
{
    public class DietCategory
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public ICollection<DietMeal> DietMeals { get; set; } = new List<DietMeal>();
    }
}
