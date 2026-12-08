using System;
using System.ComponentModel.DataAnnotations;

namespace Umuhinzi.Dtos;

public record CreateAuditReportRequest
{
    [Required, StringLength(150)]
    public required string AuditorName { get; init; }

    public required DateOnly AuditDate { get; init; }

    [StringLength(500)]
    public string? ReportUrl { get; init; }

    public required bool Passed { get; init; }

    [Range(1, long.MaxValue)]
    public required long FarmId { get; init; }
}