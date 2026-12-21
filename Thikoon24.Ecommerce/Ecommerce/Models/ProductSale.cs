namespace Ecommerce.Api.Models;

public class ProductSale
{
    public int ProductsId { get; set; }
    public int SalesId { get; set; }
    public Product Product { get; set; } = null!;
    public Sale Sale { get; set; } = null!;

    public int ProductQuantity { get; set; }
    public decimal ProductPrice { get; set; }
}
