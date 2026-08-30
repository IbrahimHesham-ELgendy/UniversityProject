using MediatR;
using University.Application.DTOs.Student;
using University.Core.Common;

namespace University.Application.Features.Students.Queries.GetStudentTranscript;


public record GetStudentTranscriptQuery(int StudentId) : IRequest<Result<StudentDetailsDto>>;
