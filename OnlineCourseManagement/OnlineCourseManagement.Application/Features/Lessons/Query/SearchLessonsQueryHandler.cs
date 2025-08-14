using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.Application.Features.Lessons.Query
{
    public class SearchLessonsQueryHandler : IRequestHandler<SearchLessonsQuery, IEnumerable<LessonDto>>
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly IMapper _mapper;

        public SearchLessonsQueryHandler(ILessonRepository lessonRepository, IMapper mapper)
        {
            _lessonRepository = lessonRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<LessonDto>> Handle(SearchLessonsQuery request, CancellationToken cancellationToken)
        {
            var lessons = await _lessonRepository.SearchLessonsByTitleAsync(request.Title, request.Page, request.PageSize);
            return _mapper.Map<IEnumerable<LessonDto>>(lessons);
        }
    }
}
