namespace MiniEshop.Domain.Entities;

public class Category
{
  public int Id { get; set; }
  public string Name { get; set; } = string.Empty;
  public List<Product> Products { get; set; } = new();
  public bool IsDeleted { get; set; } = false;
  public DateTime? DeletedAt { get; set; }
}