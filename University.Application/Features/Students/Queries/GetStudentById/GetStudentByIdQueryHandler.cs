using AutoMapper;
using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Students.Queries.GetStudentById;

public class GetStudentByIdQueryHandler : IRequestHandler<GetStudentByIdQuery, Result<StudentDetailsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetStudentByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<StudentDetailsDto>> Handle(GetStudentByIdQuery request, CancellationToken cancellationToken)
    {
        var student = await _unitOfWork.Students.GetByIdWithDetailsAsync(request.Id, cancellationToken);

        if (student is null)
            return Result.Failure<StudentDetailsDto>($"Student with ID {request.Id} not found.");

        return Result.Success(_mapper.Map<StudentDetailsDto>(student));
    }
}
