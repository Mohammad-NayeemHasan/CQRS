using MediatR;
using Microsoft.EntityFrameworkCore;
using CQRS.Data;
using CQRS.Features.Products.Dtos;

namespace CQRS.Features.Products.Queries.GetAllProducts;

// Query: সব প্রোডাক্টের তালিকা চেয়ে রিকোয়েস্ট (কোন ডাটা পরিবর্তন হয় না)
public record GetAllProductsQuery() : IRequest<List<ProductDto>>;

// Handler: কুয়েরি হ্যান্ডেল করে ডাটাবেজ থেকে ডাটা এনে দেয় (AsNoTracking ব্যবহার করে পারফরম্যান্স বাড়ানো হয়)
public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly AppDbContext _context;

    public GetAllProductsQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await _context.Products
            .AsNoTracking()
            .Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                Stock = p.Stock,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync(cancellationToken);
    }
}

