using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using CQRS.Common.Models;
using CQRS.Features.Products.Commands.CreateProduct;
using CQRS.Features.Products.Commands.UpdateProduct;
using CQRS.Features.Products.Commands.DeleteProduct;
using CQRS.Features.Products.Queries.GetProductsPaged;
using CQRS.Features.Products.Queries.GetProductById;

namespace CQRS.Controllers;

// MVC Controller: Razor View এর সাথে MediatR এর মাধ্যমে যোগাযোগ করে
public class ProductController : Controller
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // 1. সব প্রোডাক্টের তালিকা, লাইভ সার্চ ও পেজিনেশন (GET: /Product)
    public async Task<IActionResult> Index(int page = 1, int pageSize = 5, string? search = null)
    {
        var result = await _mediator.Send(new GetProductsPagedQuery(page, pageSize, search));
        return View(result);
    }

    // 2. নির্দিষ্ট প্রোডাক্টের বিস্তারিত দেখা (GET: /Product/Details/1)
    public async Task<IActionResult> Details(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    // 3. নতুন প্রোডাক্ট তৈরির ফর্ম (GET: /Product/Create)
    public IActionResult Create()
    {
        return View(new CreateProductCommand());
    }

    // 3. নতুন প্রোডাক্ট তৈরি সম্পন্ন করা (POST: /Product/Create)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductCommand command)
    {
        try
        {
            await _mediator.Send(command);
            TempData["SuccessMessage"] = "প্রোডাক্ট সফলভাবে তৈরি করা হয়েছে!";
            return RedirectToAction(nameof(Index));
        }
        catch (ValidationException ex)
        {
            // MediatR ভ্যালিডেশন এরর পেলে Razor ভিউতে দেখানোর জন্য ModelState-এ যুক্ত করা
            foreach (var error in ex.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(command);
        }
    }

    // 4. প্রোডাক্ট এডিট করার ফর্ম (GET: /Product/Edit/1)
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }

        var command = new UpdateProductCommand(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.Stock
        );

        return View(command);
    }

    // 4. প্রোডাক্ট এডিট সম্পন্ন করা (POST: /Product/Edit/1)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateProductCommand command)
    {
        command.Id = id;
        try
        {
            var result = await _mediator.Send(command);
            if (result == null)
            {
                return NotFound();
            }

            TempData["SuccessMessage"] = "প্রোডাক্ট সফলভাবে আপডেট করা হয়েছে!";
            return RedirectToAction(nameof(Index));
        }
        catch (ValidationException ex)
        {
            foreach (var error in ex.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }
            return View(command);
        }
    }

    // 5. প্রোডাক্ট ডিলিট কনফার্মেশন পেজ (GET: /Product/Delete/1)
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _mediator.Send(new GetProductByIdQuery(id));
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    // 5. প্রোডাক্ট ডিলিট সম্পন্ন করা (POST: /Product/Delete/1)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _mediator.Send(new DeleteProductCommand(id));
        TempData["SuccessMessage"] = "প্রোডাক্ট সফলভাবে ডিলিট করা হয়েছে!";
        return RedirectToAction(nameof(Index));
    }
}
