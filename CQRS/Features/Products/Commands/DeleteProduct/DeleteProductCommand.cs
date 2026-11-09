using MediatR;
using Microsoft.EntityFrameworkCore;
using CQRS.Data;

namespace CQRS.Features.Products.Commands.DeleteProduct;

// Command: প্রোডাক্ট ডিলিট করার রিকোয়েস্ট (শুধু Id প্রয়োজন)
public record DeleteProductCommand(int Id) : IRequest<bool>;

// Handler: কমান্ডটি গ্রহণ করে ডাটাবেজ থেকে মুছে ফেলে
public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
{
    private readonly AppDbContext _context;

    public DeleteProductCommandHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);

        if (product == null)
        {
            return false; // প্রোডাক্ট না পাওয়া গেলে false রিটার্ন
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync(cancellationToken);

        return true; // সফলভাবে ডিলিট হলে true রিটার্ন
    }
}

