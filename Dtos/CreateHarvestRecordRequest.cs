using System.ComponentModel.DataAnnotations;

namespace Umuhinzi.Dtos;

public record CreateHarvestRecordRequest
{
    public DateOnly HarvestDate { get; init; }

    [Range(0.0001, double.MaxValue)]
    public double YieldAmount { get; init; }

    [Required, StringLength(100)]
    public required string Method { get; init; }

    [Range(1, long.MaxValue)]
    public required long? BatchId { get; init; }
}