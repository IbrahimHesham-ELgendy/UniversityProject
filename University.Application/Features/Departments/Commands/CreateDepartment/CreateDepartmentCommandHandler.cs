using AutoMapper;
using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Departments.Commands.CreateDepartment
{
    public class CreateDepartmentCommandHandler : IRequestHandler<CreateDepartmentCommand, Result<DepartmentDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateDepartmentCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<DepartmentDto>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var faculty = await _unitOfWork.Faculties.GetByIdAsync(request.FacultyId, cancellationToken);
            if (faculty == null)
            {
                return Result.Failure<DepartmentDto>($"Faculty with ID {request.FacultyId} does not exist.");
            }

            var nameExists = await _unitOfWork.Departments.NameExistsInFacultyAsync(request.Name, request.FacultyId, null, cancellationToken);
            if (nameExists)
            {
                return Result.Failure<DepartmentDto>($"A department with the name '{request.Name}' already exists in the specified faculty.");
            }

            var department = _mapper.Map<Department>(request);

            await _unitOfWork.Departments.AddAsync(department, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<DepartmentDto>(department));
        }
    }
}
