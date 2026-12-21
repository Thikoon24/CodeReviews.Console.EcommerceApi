namespace Ecommerce.Api.Models;

public class Sale
{
    public int Id { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }

    public List<Product> Products { get; } = [];
    public List<ProductSale> ProductSales { get; } = [];
}
