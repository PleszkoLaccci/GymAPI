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
                    message = "Uj targy letrehozva",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return StatusCode(404, new
                {
                    message = "Nem sikerult felvinni az uj targyat"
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
                    message = "Nem sikerult lekerdezni a targyakat",
                    result = (object?)null
                });
            }
        }
        [HttpGet("/lessons/byId")]
        public async Task<IActionResult> GetLessonById([FromQuery] Guid id)
        {
            try
            {
                var lesson = await adatbazis.Lessons.FindAsync(id);
                if (lesson == null)
                {
                    return StatusCode(404, new
                    {
                        message = "Targy nem talalhato",
                        result = (object?)null
                    });
                }
                return Ok(new
                {
                    message = "Targy lekerdezve",
                    result = lesson
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Hiba tortent",
                    result = (object?)null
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
                        message = "Targy nem talalhato",
                        result = (object?)null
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
                        message = "Targy frissitve",
                        result = lesson
                    });
                }

            }
            catch (Exception)
            {
                return StatusCode(404, new
                {
                    message = "Nem sikerult frissiteni a targyat",
                    result = (object?)null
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
                        message = "Targy nem talalhato",
                        result = (object?)null
                    });
                }
                else
                {
                    adatbazis.Lessons.Remove(lesson);
                    await adatbazis.SaveChangesAsync();
                    return Ok(new
                    {
                        message = "Targy torolve"
                    });
                }
            }
            catch (Exception)
            {
                return StatusCode(404, new 
                {
                    message = "Nem sikerult torolni a targyat",
                    result = (object?)null
                });
            }
        }
    }
}
