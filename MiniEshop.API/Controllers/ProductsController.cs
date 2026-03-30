using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniEshop.API.DTO;
using MiniEshop.Domain.Entities;
using MiniEshop.Infrastructure.Persistence;

namespace MiniEshop.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
  private readonly MiniEshopDbContext _context;

  public ProductsController(MiniEshopDbContext context)
  {
    _context = context;
  }

  [HttpGet]
  public async Task<ActionResult<List<ProductDto>>> GetAll()
  {
    var products = await _context.Products
        .Include(p => p.Category)
        .Select(p => new ProductDto
        {
          Id = p.Id,
          Name = p.Name,
          Price = p.Price,
          CategoryId = p.CategoryId,
          CategoryName = p.Category.Name
        })
        .ToListAsync();

    return Ok(products);
  }

  [HttpGet("{id}")]
  public async Task<ActionResult<ProductDto>> GetById(int id)
  {
    var product = await _context.Products
        .Where(p => p.Id == id)
        .Select(p => new ProductDto
        {
          Id = p.Id,
          Name = p.Name,
          Price = p.Price
        })
        .FirstOrDefaultAsync();

    if (product == null)
      return NotFound();

    return Ok(product);
  }

  [HttpPost]
  public async Task<IActionResult> Create(CreateProductDto dto)
  {
    var product = new Product
    {
      Name = dto.Name,
      Price = dto.Price,
      CategoryId = dto.CategoryId
    };

    _context.Products.Add(product);
    await _context.SaveChangesAsync();

    return Ok(product.Id);
  }

  [HttpPut("{id}")]
  public async Task<IActionResult> Update(int id, UpdateProductDto dto)
  {
    var product = await _context.Products
        .FirstOrDefaultAsync(p => p.Id == id);

    if (product == null)
      return NotFound();

    product.Name = dto.Name;
    product.Price = dto.Price;
    product.CategoryId = dto.CategoryId;

    await _context.SaveChangesAsync();

    return NoContent();
  }

  [HttpDelete("{id}")]
  public async Task<IActionResult> Delete(int id)
  {
    var product = await _context.Products
        .FirstOrDefaultAsync(p => p.Id == id);

    if (product == null)
      return NotFound();

    product.IsDeleted = true;
    product.DeletedAt = DateTime.UtcNow;

    await _context.SaveChangesAsync();

    return NoContent();
  }

  [HttpPost("{id}/restore")]
  public async Task<IActionResult> Restore(int id)
  {
    var product = await _context.Products
        .IgnoreQueryFilters()
        .FirstOrDefaultAsync(p => p.Id == id);

    if (product == null)
      return NotFound();

    product.IsDeleted = false;
    product.DeletedAt = null;

    await _context.SaveChangesAsync();

    return NoContent();
  }
}