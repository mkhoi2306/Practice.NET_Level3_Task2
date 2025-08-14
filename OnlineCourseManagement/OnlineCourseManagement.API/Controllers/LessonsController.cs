using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Application.DTOs.Lesson;
using OnlineCourseManagement.Application.Features.Lessons.Command;
using OnlineCourseManagement.Application.Features.Lessons.Query;

namespace OnlineCourseManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LessonsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public LessonsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LessonDto>> GetLesson(Guid id)
        {
            var query = new GetLessonByIdQuery { Id = id };
            var lesson = await _mediator.Send(query);

            if (lesson == null)
                return NotFound($"Lesson with ID {id} not found");

            return Ok(lesson);
        }

        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<IEnumerable<LessonDto>>> GetLessonsByCourse(Guid courseId)
        {
            var query = new GetLessonsByCourseQuery { CourseId = courseId };
            var lessons = await _mediator.Send(query);
            return Ok(lessons);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<LessonDto>>> SearchLessons(
            [FromQuery] string title = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = new SearchLessonsQuery
            {
                Title = title,
                Page = page,
                PageSize = pageSize
            };
            var lessons = await _mediator.Send(query);
            return Ok(lessons);
        }

        [HttpPost]
        public async Task<ActionResult<LessonDto>> CreateLesson([FromForm] CreateLessonDto lessonDto)
        {
            try
            {
                var command = new CreateLessonCommand { LessonData = lessonDto };
                var lesson = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetLesson), new { id = lesson.Id }, lesson);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LessonDto>> UpdateLesson(Guid id, [FromForm] UpdateLessonDto lessonDto, [FromQuery] Guid instructorId)
        {
            if (id != lessonDto.Id)
                return BadRequest("Lesson ID mismatch");

            try
            {
                var command = new UpdateLessonCommand
                {
                    LessonData = lessonDto,
                    InstructorId = instructorId
                };
                var lesson = await _mediator.Send(command);
                return Ok(lesson);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteLesson(Guid id, [FromQuery] Guid instructorId)
        {
            try
            {
                var command = new DeleteLessonCommand { LessonId = id, InstructorId = instructorId };
                var result = await _mediator.Send(command);

                if (!result)
                    return NotFound($"Lesson with ID {id} not found");

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}