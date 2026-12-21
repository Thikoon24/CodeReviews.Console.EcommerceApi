using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    [Precision(18, 2)]
    public decimal Price { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public List<Sale> Sales { get; } = [];
    public List<ProductSale> ProductSales { get; } = [];
}
