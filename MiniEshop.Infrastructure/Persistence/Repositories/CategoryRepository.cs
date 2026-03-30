using Microsoft.EntityFrameworkCore;
using MiniEshop.Application.Interfaces.Persistence;
using MiniEshop.Domain.Entities;

namespace MiniEshop.Infrastructure.Persistence.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly MiniEshopDbContext _context;

    public CategoryRepository(MiniEshopDbContext context)
    {
        _context = context;
    }

    public async Task<List<Category>> GetAllAsync()
        => await _context.Categories.ToListAsync();

    public async Task<Category?> GetByIdAsync(int id)
        => await _context.Categories.FindAsync(id);

    public async Task AddAsync(Category entity)
        => await _context.Categories.AddAsync(entity);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}