using AutoMapper;
using MediatR;
using University.Application.DTOs.Classroom;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Classrooms.Commands.CreateClassroom
{
    public class CreateClassroomCommandHandler : IRequestHandler<CreateClassroomCommand, Result<ClassroomDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateClassroomCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<ClassroomDto>> Handle(CreateClassroomCommand request, CancellationToken cancellationToken)
        {
            var roomExists = await _unitOfWork.Classrooms.RoomExistsAsync(request.Building, request.Floor, request.RoomNumber, cancellationToken: cancellationToken);
            if (roomExists)
            {
                return Result.Failure<ClassroomDto>($"Room '{request.RoomNumber}' already exists in {request.Building}, Floor {request.Floor}.");
            }

            var classroom = _mapper.Map<Classroom>(request);

            await _unitOfWork.Classrooms.AddAsync(classroom, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<ClassroomDto>(classroom));
        }
    }
}
