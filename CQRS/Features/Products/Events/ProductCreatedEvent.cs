using MediatR;
using CQRS.Features.Products.Dtos;
using Microsoft.Extensions.Logging;

namespace CQRS.Features.Products.Events;

// MediatR Notification (Domain Event): এটি 1-to-Many ইভেন্ট।
// অর্থাৎ যখন একটি প্রোডাক্ট তৈরি হবে, তখন একাধিক হ্যান্ডলার আলাদাভাবে কাজ করতে পারবে।
public record ProductCreatedEvent(ProductDto Product) : INotification;

// হ্যান্ডলার ১: অডিট লগ সংরক্ষণ
public class AuditLogProductCreatedEventHandler : INotificationHandler<ProductCreatedEvent>
{
    private readonly ILogger<AuditLogProductCreatedEventHandler> _logger;

    public AuditLogProductCreatedEventHandler(ILogger<AuditLogProductCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "📋 [অডিট ইভেন্ট] নতুন প্রোডাক্ট ডাটাবেজে যুক্ত হয়েছে: #{Id} - {Name} (মূল্য: ${Price})",
            notification.Product.Id,
            notification.Product.Name,
            notification.Product.Price
        );
        return Task.CompletedTask;
    }
}

// হ্যান্ডলার ২: ইমেইল / অ্যাডমিন নোটিফিকেশন পাঠানো
public class EmailAlertProductCreatedEventHandler : INotificationHandler<ProductCreatedEvent>
{
    private readonly ILogger<EmailAlertProductCreatedEventHandler> _logger;

    public EmailAlertProductCreatedEventHandler(ILogger<EmailAlertProductCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(ProductCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "✉️ [ইমেইল সিমুলেশন] স্টোরে নতুন প্রোডাক্ট যুক্ত হয়েছে! অ্যাডমিনের কাছে নোটিফিকেশন পাঠানো হলো: '{Name}'",
            notification.Product.Name
        );
        return Task.CompletedTask;
    }
}

