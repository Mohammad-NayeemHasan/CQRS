using MediatR;
using CQRS.Data;
using CQRS.Models;
using CQRS.Features.Products.Dtos;
using CQRS.Features.Products.Events;

namespace CQRS.Features.Products.Commands.CreateProduct;

// Command: ডাটাবেজে নতুন প্রোডাক্ট তৈরি করার রিকোয়েস্ট (JSON এবং Razor Form উভয়ের জন্যই উপযোগী)
public class CreateProductCommand : IRequest<ProductDto>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public CreateProductCommand() { }

    public CreateProductCommand(string name, string description, decimal price, int stock)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }
}

// Handler: কমান্ডটি গ্রহণ করে ডাটাবেজে প্রোডাক্ট সেভ করে এবং MediatR Notification ইভেন্ট পাবলিশ করে
public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, ProductDto>
{
    private readonly AppDbContext _context;
    private readonly IPublisher _publisher; // MediatR ইভেন্ট পাবলিশ করার জন্য

    public CreateProductCommandHandler(AppDbContext context, IPublisher publisher)
    {
        _context = context;
        _publisher = publisher;
    }

    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            CreatedAt = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        var resultDto = new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CreatedAt = product.CreatedAt
        };

        // 🚀 MediatR Domain Event (Notification) পাবলিশ করা:
        // অডিট লগ ও ইমেইল অ্যালার্টের একাধিক হ্যান্ডলার স্বয়ংক্রিয়ভাবে এক্সিকিউট হবে!
        await _publisher.Publish(new ProductCreatedEvent(resultDto), cancellationToken);

        return resultDto;
    }
}
