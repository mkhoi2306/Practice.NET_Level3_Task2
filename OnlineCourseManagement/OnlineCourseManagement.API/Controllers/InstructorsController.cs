using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using OnlineCourseManagement.Application.Mappings;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstructorsController : ControllerBase
    {
        private readonly IInstructorRepository _instructorRepository;
        private readonly IMapper _mapper;

        public InstructorsController(IInstructorRepository instructorRepository, IMapper mapper)
        {
            _instructorRepository = instructorRepository;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InstructorDto>>> GetInstructors()
        {
            var instructors = await _instructorRepository.GetInstructorsWithCoursesAsync();
            var instructorDtos = _mapper.Map<IEnumerable<InstructorDto>>(instructors);
            return Ok(instructorDtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InstructorDto>> GetInstructor(Guid id)
        {
            var instructor = await _instructorRepository.GetInstructorWithCoursesAsync(id);

            if (instructor == null)
                return NotFound($"Instructor with ID {id} not found");

            var instructorDto = _mapper.Map<InstructorDto>(instructor);
            return Ok(instructorDto);
        }

        [HttpGet("email/{email}")]
        public async Task<ActionResult<InstructorDto>> GetInstructorByEmail(string email)
        {
            var instructor = await _instructorRepository.GetByEmailAsync(email);

            if (instructor == null)
                return NotFound($"Instructor with email {email} not found");

            var instructorDto = _mapper.Map<InstructorDto>(instructor);
            return Ok(instructorDto);
        }
    }
}