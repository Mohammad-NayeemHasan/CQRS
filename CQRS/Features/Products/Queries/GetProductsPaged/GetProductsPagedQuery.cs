using MediatR;
using Microsoft.EntityFrameworkCore;
using CQRS.Common.Models;
using CQRS.Data;
using CQRS.Features.Products.Dtos;

namespace CQRS.Features.Products.Queries.GetProductsPaged;

// Query: সার্চ এবং পেজিনেশন সহ প্রোডাক্ট তালিকা খোঁজা
public record GetProductsPagedQuery(
    int PageNumber = 1,
    int PageSize = 5,
    string? SearchTerm = null
) : IRequest<PagedResult<ProductDto>>;

// Handler: কুয়েরি প্রসেস করে ফিল্টারড ডাটা রিটার্ন করে
public class GetProductsPagedQueryHandler : IRequestHandler<GetProductsPagedQuery, PagedResult<ProductDto>>
{
    private readonly AppDbContext _context;

    public GetProductsPagedQueryHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProductDto>> Handle(GetProductsPagedQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize <= 0 ? 5 : request.PageSize;

        var query = _context.Products.AsNoTracking();

        // যদি সার্চ কি-ওয়ার্ড থাকে তবে নাম অথবা বিবরণে ফিল্টার করা
        if (!string.IsNullOrWhiteSpace(request.SearchTerm))
        {
            var search = request.SearchTerm.Trim();
            query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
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

        return new PagedResult<ProductDto>(items, totalCount, pageNumber, pageSize, request.SearchTerm);
    }
}

