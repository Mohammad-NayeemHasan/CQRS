using FluentValidation;
using MediatR;

namespace CQRS.Common.Behaviors;

// MediatR Pipeline Behavior: এটি মিডলওয়্যারের মতো কাজ করে।
// যেকোনো Command বা Query হ্যান্ডলারে পৌঁছানোর আগেই এই কোডটি এক্সিকিউট হয়।
public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // যদি এই রিকোয়েস্টের জন্য কোনো ভ্যালিডেটর রেজিস্টার করা থাকে
        if (_validators.Any())
        {
            var context = new ValidationContext<TRequest>(request);

            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            var failures = validationResults
                .SelectMany(r => r.Errors)
                .Where(f => f != null)
                .ToList();

            // যদি কোনো ভ্যালিডেশন এরর থাকে, তবে হ্যান্ডলারকে আর কল না করে এখান থেকেই এরর ছুড়ে দেবে
            if (failures.Count != 0)
            {
                throw new ValidationException(failures);
            }
        }

        // সব ঠিক থাকলে হ্যান্ডলারের কাছে পাস করবে
        return await next();
    }
}

