using AutoMapper;
using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Departments.Queries.GetAllDepartments
{
    public class GetAllDepartmentsQueryHandler : IRequestHandler<GetAllDepartmentsQuery, Result<IReadOnlyList<DepartmentDto>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetAllDepartmentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<IReadOnlyList<DepartmentDto>>> Handle(GetAllDepartmentsQuery request, CancellationToken cancellationToken)
        {
            IReadOnlyList<Department> departments;

            if (request.FacultyId.HasValue)
            {
                departments = departments = await _unitOfWork.Departments
                    .GetByFacultyIdPagedAsync(
                    request.FacultyId.Value,
                    request.PageIndex,
                    request.PageSize,
                    cancellationToken);
            }
            else
            {
                departments = await _unitOfWork.Departments
                    .ListPagedAsync(request.PageIndex, request.PageSize, cancellationToken);
            }

            return Result.Success(_mapper.Map<IReadOnlyList<DepartmentDto>>(departments));
        }
    }
}

