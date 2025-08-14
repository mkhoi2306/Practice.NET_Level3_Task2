using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Application.Features.Courses.Command;
using OnlineCourseManagement.Application.Features.Courses.Query;

namespace OnlineCourseManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CoursesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetAvailableCourses()
        {
            var query = new GetAvailableCoursesQuery();
            var courses = await _mediator.Send(query);
            return Ok(courses);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CourseDto>> GetCourse(Guid id)
        {
            var query = new GetCourseByIdQuery { Id = id };
            var course = await _mediator.Send(query);

            if (course == null)
                return NotFound($"Course with ID {id} not found");

            return Ok(course);
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> SearchCourses(
            [FromQuery] string title = "",
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            var query = new SearchCoursesQuery
            {
                Title = title,
                Page = page,
                PageSize = pageSize
            };
            var courses = await _mediator.Send(query);
            return Ok(courses);
        }

        [HttpGet("instructor/{instructorId}")]
        public async Task<ActionResult<IEnumerable<CourseDto>>> GetCoursesByInstructor(Guid instructorId)
        {
            var query = new GetCoursesByInstructorQuery { InstructorId = instructorId };
            var courses = await _mediator.Send(query);
            return Ok(courses);
        }

        [HttpPost]
        public async Task<ActionResult<CourseDto>> CreateCourse([FromForm] CreateCourseDto courseDto)
        {
            try
            {
                var command = new CreateCourseCommand { CourseData = courseDto };
                var course = await _mediator.Send(command);
                return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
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
        public async Task<ActionResult<CourseDto>> UpdateCourse(Guid id, [FromForm] UpdateCourseDto courseDto, [FromQuery] Guid instructorId)
        {
            if (id != courseDto.Id)
                return BadRequest("Course ID mismatch");

            try
            {
                var command = new UpdateCourseCommand
                {
                    CourseData = courseDto,
                    InstructorId = instructorId
                };
                var course = await _mediator.Send(command);
                return Ok(course);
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

        [HttpPatch("{id}/status")]
        public async Task<ActionResult> UpdateCourseStatus(Guid id, [FromBody] UpdateCourseStatusDto statusDto)
        {
            if (id != statusDto.CourseId)
                return BadRequest("Course ID mismatch");

            try
            {
                var command = new UpdateCourseStatusCommand { StatusData = statusDto };
                var result = await _mediator.Send(command);

                if (!result)
                    return BadRequest("Failed to update course status");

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

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCourse(Guid id, [FromQuery] Guid instructorId)
        {
            try
            {
                var command = new DeleteCourseCommand { CourseId = id, InstructorId = instructorId };
                var result = await _mediator.Send(command);

                if (!result)
                    return NotFound($"Course with ID {id} not found");

                return NoContent();
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}