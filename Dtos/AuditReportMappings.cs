using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class AuditReportMappings
{
    public static AuditReportResponse ToResponse(this AuditReport auditReport) => new(
        auditReport.Id,
        auditReport.AuditorName,
        auditReport.AuditDate,
        auditReport.ReportUrl,
        auditReport.Passed,
        auditReport.FarmId,
        auditReport.Farm?.Name);
}
