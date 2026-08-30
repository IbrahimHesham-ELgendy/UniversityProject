using MediatR;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace University.Application.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation(
            "Handling {RequestName} at {Time}",
            requestName, DateTime.UtcNow);

        var sw = Stopwatch.StartNew();

        var response = await next();

        sw.Stop();

        _logger.LogInformation(
            "Handled {RequestName} in {ElapsedMs}ms",
            requestName, sw.ElapsedMilliseconds);

        if (sw.ElapsedMilliseconds > 500)
            _logger.LogWarning(
                "Slow request detected: {RequestName} took {ElapsedMs}ms",
                requestName, sw.ElapsedMilliseconds);

        return response;
    }
}
