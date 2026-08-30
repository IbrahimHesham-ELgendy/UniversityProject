using AutoMapper;
using MediatR;
using University.Application.DTOs.Course;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Courses.Commands.UpdateCourse
{
    public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result<CourseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateCourseCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<CourseDto>> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(request.Id, cancellationToken);
            if (course is null)
            {
                return Result.Failure<CourseDto>($"Course with ID {request.Id} not found.");
            }
            var semester = await _unitOfWork.Semesters.GetByIdAsync(request.SemesterId, cancellationToken);

            if (semester is null)
            {
                return Result.Failure<CourseDto>($"Semester with ID {request.SemesterId} not found.");
            }

            var codeExists = await _unitOfWork.Courses.CodeExistsInSemesterAsync(request.Code, request.SemesterId, excludeCourseId: request.Id, cancellationToken: cancellationToken);
            if (codeExists)
            {
                return Result.Failure<CourseDto>($"Course with code '{request.Code}' already exists in this semester.");
            }

            var enrolledCount = await _unitOfWork.Courses.GetEnrolledCountAsync(request.Id, request.SemesterId, cancellationToken);
            if (enrolledCount > request.Capacity)
            {
                return Result.Failure<CourseDto>($"Cannot reduce capacity below current enrolled students count ({enrolledCount}).");
            }

            if (course.CreditHours != request.CreditHours && enrolledCount > 0)
            {
                return Result.Failure<CourseDto>("Cannot change credit hours after students have enrolled.");
            }

            if (request.PrerequisiteIds.Any())
            {
                foreach (var prereqId in request.PrerequisiteIds)
                {
                    var prereqCourse = await _unitOfWork.Courses
                        .GetByIdAsync(prereqId, cancellationToken);

                    if (prereqCourse is null)
                        return Result.Failure<CourseDto>(
                            $"Prerequisite course with ID {prereqId} not found.");
                }
            }

            _mapper.Map(request, course);
            course.UpdatedAt = DateTime.UtcNow;

            var existingPrereqs = await _unitOfWork.CoursePrerequisites.GetByCourseIdAsync(request.Id, cancellationToken);
            await _unitOfWork.CoursePrerequisites.DeleteRangeAsync(existingPrereqs, cancellationToken);

            if (request.PrerequisiteIds.Any())
            {
                foreach (var prereqId in request.PrerequisiteIds)
                {
                    await _unitOfWork.CoursePrerequisites.AddAsync(new CoursePrerequisite
                    {
                        CourseId = course.Id,
                        PrerequisiteCourseId = prereqId
                    }, cancellationToken);
                }
            }

            _unitOfWork.Courses.Update(course);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var updated = await _unitOfWork.Courses
                .GetByIdWithDetailsAsync(course.Id, cancellationToken);

            return Result.Success(_mapper.Map<CourseDto>(updated!));
        }
    }
}
