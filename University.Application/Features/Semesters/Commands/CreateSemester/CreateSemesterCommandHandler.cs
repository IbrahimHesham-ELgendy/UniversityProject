using AutoMapper;
using MediatR;
using University.Application.DTOs.Semester;
using University.Core.Common;
using University.Core.Entities;
using University.Core.Interfaces;

namespace University.Application.Features.Semesters.Commands.CreateSemester
{
    public class CreateSemesterCommandHandler : IRequestHandler<CreateSemesterCommand, Result<SemesterDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CreateSemesterCommandHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<SemesterDto>> Handle(CreateSemesterCommand request, CancellationToken cancellationToken)
        {
            var hasOpenSemester = await _unitOfWork.Semesters.HasOpenSemesterAsync(cancellationToken);
            if (hasOpenSemester)
            {
                return Result.Failure<SemesterDto>("Cannot create a new semester while another semester is still active. " +
                                                   "Please close the current semester first.");
            }

            var semester = _mapper.Map<Semester>(request);

            await _unitOfWork.Semesters.AddAsync(semester, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Success(_mapper.Map<SemesterDto>(semester));
        }
    }
}
