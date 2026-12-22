using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Api.DTOs.Products;

public class ProductDtos
{
    public record ProductDTO(int Id, string Name, decimal Price, int CategoryId, string CategoryName);

    public record CreateProductDto
    {
        [Required, MaxLength(150)]
        public required string Name { get; init; }

        [Required, Range(0.01, 100000)]
        public required decimal Price { get; init; }

        [Required, Range(1, int.MaxValue)]
        public required int CategoryId { get; init; }
    }

    public record UpdateProductDto
    {
        [Required, MaxLength(150)]
        public required string Name { get; init; }

        [Required, Range(1, int.MaxValue)]
        public required int CategoryId { get; init; }
    }
}
