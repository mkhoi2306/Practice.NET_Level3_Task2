using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.Application.Features.Courses.Query
{
    public class GetCoursesByInstructorQueryHandler : IRequestHandler<GetCoursesByInstructorQuery, IEnumerable<CourseDto>>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public GetCoursesByInstructorQueryHandler(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> Handle(GetCoursesByInstructorQuery request, CancellationToken cancellationToken)
        {
            var courses = await _courseRepository.GetCoursesByInstructorAsync(request.InstructorId);
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
    }
}
