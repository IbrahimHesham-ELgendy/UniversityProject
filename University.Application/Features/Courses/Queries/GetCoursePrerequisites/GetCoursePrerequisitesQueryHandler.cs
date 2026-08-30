using AutoMapper;
using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Courses.Queries.GetCoursePrerequisites
{
    public class GetCoursePrerequisitesQueryHandler
    : IRequestHandler<GetCoursePrerequisitesQuery, Result<IReadOnlyList<CourseSummaryDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetCoursePrerequisitesQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<CourseSummaryDto>>> Handle(GetCoursePrerequisitesQuery request, CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(request.CourseId, cancellationToken);

            if (course is null)
            {
                return Result.Failure<IReadOnlyList<CourseSummaryDto>>($"Course with ID {request.CourseId} not found.");
            }

            var prerequisites = await _unitOfWork.Courses.GetPrerequisitesAsync(request.CourseId, cancellationToken);

            return Result.Success(_mapper.Map<IReadOnlyList<CourseSummaryDto>>(prerequisites));
        }
    }
}
