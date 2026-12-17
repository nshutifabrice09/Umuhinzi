using System.ComponentModel.DataAnnotations;

namespace Umuhinzi.Dtos;

public record CreateCertificateRequest
{
    [Required, StringLength(200)]
    public required string Title { get; init; }

    [Required, StringLength(200)]
    public required string IssuingOrganization { get; init; }

    public required DateOnly IssuedDate { get; init; }

    public DateOnly? ExpiryDate { get; init; }

    [StringLength(500)]
    public string? DocumentUrl { get; init; }

    [Range(1, long.MaxValue)]
    public required long FarmId { get; init; }
}