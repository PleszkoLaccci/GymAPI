using System.ComponentModel.DataAnnotations;

namespace GymAPI.DTOS
{
    public class AssignLessonToMemberDTO
    {
        [Required]
        public Guid MemberId { get; set; }
        [Required]
        public Guid LessonId { get; set; }

    }
}
