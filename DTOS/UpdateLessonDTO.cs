using System.ComponentModel.DataAnnotations;

namespace GymAPI.DTOS
{
    public class UpdateLessonDTO
    {
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Trainer { get; set; }
        [Required]
        public int? DurationMinutes { get; set; }
        [Required]
        public int? Level { get; set; }
    }
}
