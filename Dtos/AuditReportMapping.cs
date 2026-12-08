using System;
using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class AuditReportMapping
{
    public static AuditReportResponse ToResponse(this AuditReport x) => new(
        x.Id,
        x.AuditorName,
        x.AuditDate,
        x.ReportUrl,
        x.Passed,
        x.FarmId,
        x.Farm?.Name
        );
}
