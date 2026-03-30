using MiniEshop.Domain.Entities;

namespace MiniEshop.Application.Interfaces.Persistence;

public interface ICategoryRepository
{
    Task<List<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task AddAsync(Category entity);
    Task SaveChangesAsync();
}