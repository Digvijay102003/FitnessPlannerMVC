using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FitnessPlannerMVC.Models
{
    public class Workout
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }

        public string? Description { get; set; }

        [Required]
        public int Duration { get; set; }

        public string? ImagePath { get; set; }

        public string? VideoUrl { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public WorkoutCategory? Category { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }


    }
}
