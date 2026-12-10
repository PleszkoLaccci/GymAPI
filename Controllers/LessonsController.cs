using GymAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using GymAPI.DTOS;
using Microsoft.EntityFrameworkCore;

namespace GymAPI.Controllers
{
    [Route("/lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext adatbazis;
        public LessonsController(GymdbContext context)
        {
            adatbazis = context;
        }

        [HttpPost("/lessons/newLesson")]
        public async Task<ActionResult<Lesson>> NewLesson(AddLessonDTO addLessonDTO)
        {
            try
            {
                var lesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = addLessonDTO.Name,
                    Trainer = addLessonDTO.Trainer,
                    DurationMinutes = addLessonDTO.DurationMinutes,
                    Level = addLessonDTO.Level,
                    RegTime = DateTime.Now
                };
                await adatbazis.Lessons.AddAsync(lesson);
                await adatbazis.SaveChangesAsync();

                return StatusCode(201, new
                {
                    message = "fasza",
                    lessonId = lesson.Id
                });
            }
            catch (Exception)
            {
                return StatusCode(404, new
                {
                    message = "nem jo gec"
                });
            }
        }
        [HttpGet("/lessons/allLesson")]
        public async Task<ActionResult<List<Lesson>>> GetAllLessons()
        {
            try
            {
                var lessons = await adatbazis.Lessons.ToListAsync();
                return Ok(lessons);
            }
            catch (Exception)
            {
                return StatusCode(404, new
                {
                    message = "nem jo gec"
                });
            }
        }
        [HttpGet("/lessons/byId/{id}")]
        public async Task<IActionResult> GetLessonById(Guid id)
        {
            try
            {
                var lesson = await adatbazis.Lessons.FindAsync(id);
                if (lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "valami nem jo gec"
                    });
                }
                return Ok(lesson);
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "nem jo gec"
                });
            }
        }
        [HttpPut("/lessons/update")]
        public async Task<IActionResult> UpdateLesson([FromQuery] Guid id,[FromBody] UpdateLessonDTO updateLessonDTO)
        {
            try
            {
                var lesson = await adatbazis.Lessons.FindAsync(id);

                if(lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "valami nem jo gec"
                    });
                }
                else
                {
                    lesson.Name = updateLessonDTO.Name;
                    lesson.Trainer = updateLessonDTO.Trainer;
                    lesson.DurationMinutes = updateLessonDTO.DurationMinutes;
                    lesson.Level = updateLessonDTO.Level;
                    await adatbazis.SaveChangesAsync();
                    return Ok(new
                    {
                        message = "fasza",
                        lesson = lesson
                    });
                }

            }
            catch (Exception)
            {
                return StatusCode(404, new
                {
                    message = "nem jo gec"
                });
            }
        }
        [HttpDelete("/lessons/deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var lesson = await adatbazis.Lessons.FindAsync(id);
                if (lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "valami nem jo gec"
                    });
                }
                else
                {
                    adatbazis.Lessons.Remove(lesson);
                    await adatbazis.SaveChangesAsync();
                    return Ok(new
                    {
                        message = "fasza"
                    });
                }
            }
            catch (Exception)
            {
                return StatusCode(404, new 
                {
                    message = "nem jo gec"
                });
            }
        }
    }
}
