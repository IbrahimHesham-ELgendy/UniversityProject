using AutoMapper;
using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Queries.GetAllStudents;

public class GetAllStudentsQueryHandler : IRequestHandler<GetAllStudentsQuery, Result<IReadOnlyList<StudentDto>>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetAllStudentsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IReadOnlyList<StudentDto>>> Handle(GetAllStudentsQuery request, CancellationToken cancellationToken)
    {
        var students = await _unitOfWork.Students.GetFilteredAsync(request.DepartmentId,
                                                                   request.Level,
                                                                   request.Status,
                                                                   request.PageIndex,
                                                                   request.PageSize,
                                                                   cancellationToken);

        return Result.Success(_mapper.Map<IReadOnlyList<StudentDto>>(students));
    }
}
