using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CQRS.Common.Behaviors;

// Performance & Diagnostic Logging Behavior:
// প্রতিটি Command ও Query সম্পন্ন হতে কত সময় লাগছে তা স্বয়ংক্রিয়ভাবে পরিমাপ করে লগ করে।
public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        _logger.LogInformation("[MediatR Request] শুরু হচ্ছে: {RequestName}", requestName);

        var stopwatch = Stopwatch.StartNew();

        var response = await next();

        stopwatch.Stop();
        var elapsedMilliseconds = stopwatch.ElapsedMilliseconds;

        if (elapsedMilliseconds > 500)
        {
            _logger.LogWarning(
                "[পারফরম্যান্স সতর্কতা] {RequestName} সম্পন্ন হতে অতিরিক্ত সময় লেগেছে ({ElapsedMilliseconds} ms)",
                requestName, elapsedMilliseconds);
        }
        else
        {
            _logger.LogInformation(
                "[MediatR Response] সম্পন্ন হয়েছে: {RequestName} ({ElapsedMilliseconds} ms)",
                requestName, elapsedMilliseconds);
        }

        return response;
    }
}

