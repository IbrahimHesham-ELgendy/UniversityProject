using AutoMapper;
using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Departments.Commands.UpdateDepartment
{
    public class UpdateDepartmentCommandHandler : IRequestHandler<UpdateDepartmentCommand, Result<DepartmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public UpdateDepartmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<DepartmentDto>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Departments.GetByIdAsync(request.Id, cancellationToken);
            if (department == null)
            {
                return Result.Failure<DepartmentDto>($"Department with ID {request.Id} not found.");
            }

            if (department.FacultyId != request.FacultyId)
            {
                var faculty = await _unitOfWork.Faculties.GetByIdAsync(request.FacultyId, cancellationToken);
                if (faculty == null)
                {
                    return Result.Failure<DepartmentDto>($"Faculty with ID {request.FacultyId} not found.");
                }
            }

            var nameExists = await _unitOfWork.Departments.NameExistsInFacultyAsync(request.Name,
                                                                                    request.FacultyId,
                                                                                    excludeDepartmentId: request.Id,
                                                                                    cancellationToken: cancellationToken);
            if (nameExists)
            {
                return Result.Failure<DepartmentDto>($"A department with the name '{request.Name}' already exists in the specified faculty.");
            }

            _mapper.Map(request, department);
            department.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Departments.Update(department);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<DepartmentDto>(department));
        }
    }
}
