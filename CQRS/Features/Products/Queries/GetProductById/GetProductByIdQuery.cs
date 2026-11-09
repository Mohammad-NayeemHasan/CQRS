using MediatR;
using Microsoft.EntityFrameworkCore;
using CQRS.Data;
using CQRS.Features.Products.Dtos;

namespace CQRS.Features.Products.Queries.GetProductById;

// Query: নির্দিষ্ট একটি আইডি দিয়ে প্রোডাক্ট খোঁজার রিকোয়েস্ট
public record GetProductByIdQuery(int Id) : IRequest<ProductDto?>;

// Handler: কুয়েরি হ্যান্ডেল করে আইডি দিয়ে সিঙ্গেল প্রোডাক্ট রিটার্ন করে
public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto?>
{
    private readonly AppDbContext _context;

    public GetProductByIdQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ProductDto?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CreatedAt = p.CreatedAt
            })
            .FirstOrDefaultAsync(cancellationToken);
    }
}

