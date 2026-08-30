using AutoMapper;
using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Courses.Queries.GetCourseById
{
    public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Result<CourseDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetCourseByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<CourseDetailsDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses.GetByIdWithDetailsAsync(request.Id, cancellationToken);
            if (course is null)
            {
                return Result.Failure<CourseDetailsDto>($"Course with ID {request.Id} not found.");
            }

            return Result.Success(_mapper.Map<CourseDetailsDto>(course));
        }
    }
}
