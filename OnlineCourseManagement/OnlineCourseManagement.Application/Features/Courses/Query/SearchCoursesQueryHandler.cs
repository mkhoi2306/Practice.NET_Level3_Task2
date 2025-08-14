using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.Application.Features.Courses.Query
{
    public class SearchCoursesQueryHandler : IRequestHandler<SearchCoursesQuery, IEnumerable<CourseDto>>
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public SearchCoursesQueryHandler(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CourseDto>> Handle(SearchCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses = await _courseRepository.SearchCoursesByTitleAsync(request.Title, request.Page, request.PageSize);
            return _mapper.Map<IEnumerable<CourseDto>>(courses);
        }
    }
}
