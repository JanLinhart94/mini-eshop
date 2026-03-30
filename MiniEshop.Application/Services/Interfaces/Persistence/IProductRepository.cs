using MiniEshop.Domain.Entities;

namespace MiniEshop.Application.Interfaces.Persistence;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product entity);
    Task SaveChangesAsync();
}