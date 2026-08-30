using AutoMapper;
using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Courses.Commands.CreateCourse
{
    public class CreateCourseCommandHandler : IRequestHandler<CreateCourseCommand, Result<CourseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateCourseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<CourseDto>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(request.DepartmentId);
            if (department == null)
            {
                return Result.Failure<CourseDto>($"Department with ID {request.DepartmentId} not found.");
            }

            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.SemesterId);
            if (semester == null)
            {
                return Result.Failure<CourseDto>($"Semester with ID {request.SemesterId} not found.");
            }

            if (!semester.IsActive)
            {
                return Result.Failure<CourseDto>("Cannot add courses to an inactive semester.");
            }

            var codeExists = await _unitOfWork.Courses.CodeExistsInSemesterAsync(request.Code, request.SemesterId, cancellationToken: cancellationToken);
            if (codeExists)
            {
                return Result.Failure<CourseDto>($"Course with code '{request.Code}' already exists in this semester.");
            }

            if (request.PrerequisiteIds.Any())
            {
                foreach (var prereqId in request.PrerequisiteIds)
                {
                    var prereqCourse = await _unitOfWork.Courses.GetByIdAsync(prereqId);
                    if (prereqCourse == null)
                    {
                        return Result.Failure<CourseDto>($"Prerequisite course with ID {prereqId} not found.");
                    }
                }
            }

            var course = _mapper.Map<Course>(request);

            await _unitOfWork.Courses.AddAsync(course);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<CourseDto>(course));
        }
    }
}
