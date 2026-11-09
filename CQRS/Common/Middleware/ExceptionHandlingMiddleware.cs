using System.Net;
using System.Text.Json;
using FluentValidation;

namespace CQRS.Common.Middleware;

// গ্লোবাল এক্সেপশন ও ভ্যালিডেশন মিডলওয়্যার
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            // যদি এটি API রিকোয়েস্ট (/api/...) হয়, তবে JSON 400 Bad Request পাঠাবে
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
                context.Response.ContentType = "application/json";

                var errors = ex.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );

                var response = new
                {
                    title = "Validation Failed",
                    status = 400,
                    errors = errors
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            else
            {
                // MVC Razor View এর ক্ষেত্রে কন্ট্রোলারে ক্যাচ করার জন্য রিথ্রো করবে
                throw;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "একটি অপ্রত্যাশিত ত্রুটি ঘটেছে।");

            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                context.Response.ContentType = "application/json";

                var response = new
                {
                    title = "Internal Server Error",
                    status = 500,
                    detail = ex.Message
                };

                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
            else
            {
                throw;
            }
        }
    }
}
