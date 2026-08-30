using AutoMapper;
using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Classrooms.Commands.UpdateClassroom
{
    public class UpdateClassroomCommandHandler : IRequestHandler<UpdateClassroomCommand, Result<ClassroomDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateClassroomCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<ClassroomDto>> Handle(UpdateClassroomCommand request, CancellationToken cancellationToken)
        {
            var classroom = await _unitOfWork.Classrooms.GetByIdAsync(request.Id, cancellationToken);
            if (classroom == null)
            {
                return Result.Failure<ClassroomDto>($"Classroom with ID {request.Id} not found.");
            }

            var roomExists = await _unitOfWork.Classrooms.ExistsAsync(c => c.Building == request.Building && c.Floor == request.Floor && c.RoomNumber == request.RoomNumber && c.Id != request.Id, cancellationToken);
            if (roomExists)
            {
                return Result.Failure<ClassroomDto>($"Room '{request.RoomNumber}' already exists in {request.Building}, Floor {request.Floor}.");
            }

            if (request.Capacity < classroom.Capacity)
            {
                var maxEnrolled = await _unitOfWork.Classrooms.GetMaxEnrolledCountAsync(request.Id, cancellationToken);
                if (request.Capacity < maxEnrolled)
                {
                    return Result.Failure<ClassroomDto>($"Cannot reduce capacity below current maximum enrollment " +
                                                        $"({maxEnrolled} students) in scheduled courses.");
                }
            }

            _mapper.Map(request, classroom);
            classroom.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Classrooms.Update(classroom);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<ClassroomDto>(classroom));

        }
    }
}
