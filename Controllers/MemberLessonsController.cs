using GymAPI.DTOS;
using GymAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymAPI.Controllers
{
    [Route("/memberlesson")]
    [ApiController]
    public class MemberLessonsController : ControllerBase
    {
        private readonly GymdbContext adatbazis;
        public MemberLessonsController(GymdbContext context)
        {
            adatbazis = context;
        }


        [HttpPost("/memberlesson/assignLesson")]
        public async Task<ActionResult> AssignLessonToMember(AssignLessonToMemberDTO assignLessonToMemberDTO)
        {
            try
            {
                var member = await adatbazis.Members.FindAsync(assignLessonToMemberDTO.MemberId);
                var lesson = await adatbazis.Lessons.FindAsync(assignLessonToMemberDTO.LessonId);

                if (member == null || lesson == null)
                {
                    return NotFound(new 
                    {
                        message = "nemfasza"
                    });
                }

                member.Lessons.Add(lesson);
                await adatbazis.SaveChangesAsync();

                return StatusCode(201, new 
                {
                    message = "fasza" 
                });
            }

            catch (Exception)
            {
                return StatusCode(500, new 
                {
                    message = "valami nem jo gec"
                });
            }
        }
        [HttpDelete("/memberlesson/deleteLesson")]
        public async Task<ActionResult> DeleteLessonFromMember(AssignLessonToMemberDTO assignLessonToMemberDTO)
        {
            try
            {
                var member = await adatbazis.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == assignLessonToMemberDTO.MemberId);
                var lesson = await adatbazis.Lessons.FindAsync(assignLessonToMemberDTO.LessonId);
                if (member == null || lesson == null)
                {
                    return NotFound(new
                    {
                        message = "nemfasza"
                    });
                }
                member.Lessons.Remove(lesson);
                await adatbazis.SaveChangesAsync();
                return Ok(new
                {
                    message = "fasza"
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }
        [HttpGet("/memberlesson/allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await adatbazis.Members.Include(m => m.Lessons).ToListAsync();
                return Ok(members);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }

        [HttpGet("/memberlesson/memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons(Guid memberId)
        {
            try
            {
                var member = await adatbazis.Members.Include(m => m.Lessons).FirstOrDefaultAsync(m => m.Id == memberId);
                if (member == null)
                {
                    return StatusCode(404, new
                    {
                        message = "nem jo gec valami"
                    });
                }
                return Ok(member);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "valami nem jo gec"
                });
            }
        }
    }
}
