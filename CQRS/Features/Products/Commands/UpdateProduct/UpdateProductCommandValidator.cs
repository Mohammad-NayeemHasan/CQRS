using FluentValidation;

namespace CQRS.Features.Products.Commands.UpdateProduct;

public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("প্রোডাক্ট আইডি ভ্যালিড হতে হবে।");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("প্রোডাক্টের নাম খালি রাখা যাবে না।")
            .MinimumLength(3).WithMessage("প্রোডাক্টের নাম কমপক্ষে ৩ অক্ষরের হতে হবে।")
            .MaximumLength(100).WithMessage("প্রোডাক্টের নাম ১০০ অক্ষরের বেশি হতে পারবে না।");

        RuleFor(x => x.Price)
            .GreaterThan(0).WithMessage("প্রোডাক্টের মূল্য অবশ্যই ০ এর চেয়ে বেশি হতে হবে।");

        RuleFor(x => x.Stock)
            .GreaterThanOrEqualTo(0).WithMessage("স্টক সংখ্যা ঋণাত্মক হতে পারবে না।");
    }
}

