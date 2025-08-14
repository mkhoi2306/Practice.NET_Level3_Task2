using AutoMapper;
using MediatR;
using OnlineCourseManagement.Application.DTOs.Course;
using OnlineCourseManagement.Domain.Repositories;

namespace OnlineCourseManagement.Application.Features.Lessons.Query
{
    public class GetLessonByIdQueryHandler : IRequestHandler<GetLessonByIdQuery, LessonDto?>
    {
        private readonly ILessonRepository _lessonRepository;
        private readonly IMapper _mapper;

        public GetLessonByIdQueryHandler(ILessonRepository lessonRepository, IMapper mapper)
        {
            _lessonRepository = lessonRepository;
            _mapper = mapper;
        }

        public async Task<LessonDto?> Handle(GetLessonByIdQuery request, CancellationToken cancellationToken)
        {
            var lesson = await _lessonRepository.GetLessonWithCourseAsync(request.Id);
            return lesson != null ? _mapper.Map<LessonDto>(lesson) : null;
        }
    }
}
