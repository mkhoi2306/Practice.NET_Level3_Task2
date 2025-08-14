using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Application.Mappings;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IMapper _mapper;

        public StudentsController(
            IStudentRepository studentRepository,
            IEnrollmentRepository enrollmentRepository,
            IMapper mapper)
        {
            _studentRepository = studentRepository;
            _enrollmentRepository = enrollmentRepository;
            _mapper = mapper;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudentDto>> GetStudent(Guid id)
        {
            var student = await _studentRepository.GetStudentWithEnrollmentsAsync(id);

            if (student == null)
                return NotFound($"Student with ID {id} not found");

            var studentDto = _mapper.Map<StudentDto>(student);
            return Ok(studentDto);
        }

        [HttpGet("{id}/courses")]
        public async Task<ActionResult> GetEnrolledCourses(Guid id)
        {
            var courses = await _studentRepository.GetEnrolledCoursesAsync(id);
            return Ok(courses);
        }

        [HttpPost("{studentId}/enroll/{courseId}")]
        public async Task<ActionResult> EnrollInCourse(Guid studentId, Guid courseId)
        {
            try
            {
                // Check if already enrolled
                var existingEnrollment = await _enrollmentRepository.GetEnrollmentAsync(studentId, courseId);
                if (existingEnrollment != null)
                    return BadRequest("Student is already enrolled in this course");

                var enrollment = new Domain.Entities.Enrollment
                {
                    StudentId = studentId,
                    CourseId = courseId,
                    EnrollmentDate = DateTime.UtcNow,
                    Status = "Active",
                    Progress = 0
                };

                await _enrollmentRepository.AddAsync(enrollment);
                return CreatedAtAction("GetEnrollment", new { id = enrollment.Id }, enrollment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet("enrollment/{id}")]
        public async Task<ActionResult<EnrollmentDto>> GetEnrollment(Guid id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);

            if (enrollment == null)
                return NotFound($"Enrollment with ID {id} not found");

            var enrollmentDto = _mapper.Map<EnrollmentDto>(enrollment);
            return Ok(enrollmentDto);
        }
    }
}