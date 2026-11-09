using MediatR;
using Microsoft.AspNetCore.Mvc;
using CQRS.Common.Models;
using CQRS.Features.Products.Commands.CreateProduct;
using CQRS.Features.Products.Commands.UpdateProduct;
using CQRS.Features.Products.Commands.DeleteProduct;
using CQRS.Features.Products.Queries.GetAllProducts;
using CQRS.Features.Products.Queries.GetProductsPaged;
using CQRS.Features.Products.Queries.GetProductById;
using CQRS.Features.Products.Dtos;

namespace CQRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // 1. CREATE: নতুন প্রোডাক্ট যোগ করা (Command)
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    // 2. READ ALL: সব প্রোডাক্ট দেখা (Query)
    [HttpGet]
    [ProducesResponseType(typeof(List<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllProductsQuery());
        return Ok(result);
    }

    // 2.1 READ PAGED: পেজিনেশন ও সার্চ সহ প্রোডাক্ট দেখা (Query)
    [HttpGet("paged")]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 5, [FromQuery] string? search = null)
    {
        var result = await _mediator.Send(new GetProductsPagedQuery(page, pageSize, search));
        return Ok(result);
    }

    // 3. READ ONE: আইডি দিয়ে নির্দিষ্ট প্রোডাক্ট দেখা (Query)
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _mediator.Send(new GetProductByIdQuery(id));
        if (result == null)
        {
            return NotFound(new { message = $"Product with ID {id} not found." });
        }
        return Ok(result);
    }

    // 4. UPDATE: প্রোডাক্টের তথ্য আপডেট করা (Command)
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProductRequest request)
    {
        var command = new UpdateProductCommand(id, request.Name, request.Description, request.Price, request.Stock);
        var result = await _mediator.Send(command);

        if (result == null)
        {
            return NotFound(new { message = $"Product with ID {id} not found." });
        }

        return Ok(result);
    }

    // 5. DELETE: প্রোডাক্ট মুছে ফেলা (Command)
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await _mediator.Send(new DeleteProductCommand(id));

        if (!isDeleted)
        {
            return NotFound(new { message = $"Product with ID {id} not found." });
        }

        return Ok(new { message = $"Product with ID {id} deleted successfully." });
    }
}

public record UpdateProductRequest(
    string Name,
    string Description,
    decimal Price,
    int Stock
);
