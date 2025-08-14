using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.Application.Features.Courses.Query
{
    public class GetAvailableCoursesQueryHandler : IRequestHandler<GetAvailableCoursesQuery, IEnumerable<CourseDto>>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public GetAvailableCoursesQueryHandler(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> Handle(GetAvailableCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses = await _courseRepository.GetAvailableCoursesAsync();
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
    }
}
