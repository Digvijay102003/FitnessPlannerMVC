using System.ComponentModel.DataAnnotations;

namespace FitnessPlannerMVC.Models
{
    public class WorkoutCategory
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        public List<Workout>? Workouts { get; set; }
    }
}
