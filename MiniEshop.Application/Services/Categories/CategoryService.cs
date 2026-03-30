using MiniEshop.Domain.Entities;
using MiniEshop.Application.Interfaces.Persistence;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<Category>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<Category?> GetByIdAsync(int id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<int> CreateAsync(CreateCategoryDto dto)
    {
        var entity = new Category
        {
            Name = dto.Name
        };

        await _repository.AddAsync(entity);
        await _repository.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<bool> UpdateAsync(UpdateCategoryDto dto)
    {
        var entity = await _repository.GetByIdAsync(dto.Id);

        if (entity == null) return false;

        entity.Name = dto.Name;

        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null) return false;

        entity.IsDeleted = true;
        entity.DeletedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> RestoreAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);

        if (entity == null) return false;

        entity.IsDeleted = false;
        entity.DeletedAt = null;

        await _repository.SaveChangesAsync();
        return true;
    }
}