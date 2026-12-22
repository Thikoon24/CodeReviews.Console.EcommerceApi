using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Api.DTOs.Sales;

public record SaleItemDto(int ProductId, string ProductName, int ProductQuantity, decimal ProductPrice);

public record SaleDto(int Id, DateTime CreatedAt, decimal TotalAmount, List<SaleItemDto> Items);

public record CreateSaleItemDto
{
    [Required, Range(1, int.MaxValue)]
    public required int ProductId { get; init; }

    [Required, Range(1, 1000)]
    public required int Quantity { get; init; }
}

public record CreateSaleDto
{
    [Required, MinLength(1)]
    public required List<CreateSaleItemDto> Items { get; init; }
}