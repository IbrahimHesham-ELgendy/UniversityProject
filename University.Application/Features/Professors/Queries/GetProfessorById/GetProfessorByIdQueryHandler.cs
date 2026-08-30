using AutoMapper;
using MediatR;
using University.Application.DTOs.Professor;
using University.Core.Common;
using University.Core.Interfaces;

namespace University.Application.Features.Professors.Queries.GetProfessorById;

public class GetProfessorByIdQueryHandler : IRequestHandler<GetProfessorByIdQuery, Result<ProfessorDetailsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public GetProfessorByIdQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<ProfessorDetailsDto>> Handle(GetProfessorByIdQuery request, CancellationToken cancellationToken)
    {
        var professor = await _unitOfWork.Professors.GetByIdWithDetailsAsync(request.Id, cancellationToken);

        if (professor is null)
        {
            return Result.Failure<ProfessorDetailsDto>($"Professor with ID {request.Id} not found.");
        }

        return Result.Success(_mapper.Map<ProfessorDetailsDto>(professor));
    }
}
