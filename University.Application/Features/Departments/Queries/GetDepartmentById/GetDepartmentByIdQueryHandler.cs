using AutoMapper;
using MediatR;
using University.Application.DTOs.Department;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Departments.Queries.GetDepartmentById
{
    public class GetDepartmentByIdQueryHandler : IRequestHandler<GetDepartmentByIdQuery, Result<DepartmentDetailsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public GetDepartmentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<DepartmentDetailsDto>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Departments.GetByIdWithDetailsAsync(request.Id, cancellationToken);
            if (department == null)
            {
                return Result.Failure<DepartmentDetailsDto>($"Department with Id {request.Id} not found.");
            }

            return Result.Success(_mapper.Map<DepartmentDetailsDto>(department));
        }
    }
}
