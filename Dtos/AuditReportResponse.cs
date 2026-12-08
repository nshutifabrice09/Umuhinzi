namespace Umuhinzi.Dtos;

public record AuditReportResponse(
    long Id,
    string AuditorName,
    DateOnly AuditDate,
    string? ReportUrl,
    bool Passed,
    long? FarmId,
    string? FarmName);

