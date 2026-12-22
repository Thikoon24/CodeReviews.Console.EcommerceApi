using System.ComponentModel.DataAnnotations;

namespace Ecommerce.Api.DTOs.Categories;

public class CategoryDtos
{
    public record CategoryDTO(int Id, string Name);

    public record CreateCategoryDTO
    {
        [Required, MaxLength(100)]
        public required string Name { get; init; }
    }
}
