using System.ComponentModel.DataAnnotations;

namespace Umuhinzi.Dtos;

public record CreateProductRequest
{
    [Required, StringLength(150)]
    public required string Name { get; init; }

    [Required, StringLength(100)]
    public required string Category { get; init; }

    [Required, StringLength(50)]
    public required string UnitOfMeasurement { get; init; }
}