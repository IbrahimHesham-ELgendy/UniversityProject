using AutoMapper;
using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Courses.Queries.GetAllCourses
{
    public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, Result<IReadOnlyList<CourseDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllCoursesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<CourseDto>>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
        {
            var courses = await _unitOfWork.Courses.GetFilteredAsync(request.DepartmentId,
                                                                     request.SemesterId,
                                                                     request.IsFull,
                                                                     request.PageIndex,
                                                                     request.PageSize,
                                                                     cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<CourseDto>>(courses)); ;
        }
    }
}
