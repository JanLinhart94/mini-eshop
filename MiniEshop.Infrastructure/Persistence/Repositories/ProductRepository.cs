using Microsoft.EntityFrameworkCore;
using MiniEshop.Application.Interfaces.Persistence;
using MiniEshop.Domain.Entities;

namespace MiniEshop.Infrastructure.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly MiniEshopDbContext _context;

    public ProductRepository(MiniEshopDbContext context)
    {
        _context = context;
    }

    public async Task<List<Product>> GetAllAsync()
        => await _context.Products.ToListAsync();

    public async Task<Product?> GetByIdAsync(int id)
        => await _context.Products.FindAsync(id);

    public async Task AddAsync(Product entity)
        => await _context.Products.AddAsync(entity);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}