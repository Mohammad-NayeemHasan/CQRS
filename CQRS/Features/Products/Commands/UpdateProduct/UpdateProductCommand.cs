using MediatR;
using Microsoft.EntityFrameworkCore;
using CQRS.Data;
using CQRS.Features.Products.Dtos;

namespace CQRS.Features.Products.Commands.UpdateProduct;

// Command: প্রোডাক্টের তথ্য আপডেট করার জন্য ক্লাস (JSON এবং Razor Form উভয়ের জন্যই উপযোগী)
public class UpdateProductCommand : IRequest<ProductDto?>
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public UpdateProductCommand() { }

    public UpdateProductCommand(int id, string name, string description, decimal price, int stock)
    {
        Id = id;
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
    }
}

// Handler: কমান্ডটি গ্রহণ করে আইডি দিয়ে খুঁজে ডাটাবেজ আপডেট করে
public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    private readonly AppDbContext _context;

    public UpdateProductCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDto?> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product == null)
        {
            return null; // প্রোডাক্ট খুঁজে না পেলে null রিটার্ন করবে
        }

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _context.SaveChangesAsync(cancellationToken);

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            CreatedAt = product.CreatedAt
        };
    }
}
