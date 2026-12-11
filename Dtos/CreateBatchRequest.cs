using System.ComponentModel.DataAnnotations;

namespace Umuhinzi.Dtos;

public record CreateBatchRequest
{
    public required DateOnly HarvestDate { get; init; }

    [StringLength(100)]
    public string? OriginCoordinates { get; init; }

    [StringLength(500)]
    public string? QrCodeUrl { get; init; }

    [Range(1, long.MaxValue)]
    public required long ProductId { get; init; }

    [Range(1, long.MaxValue)]
    public required long FarmId { get; init; }
}
