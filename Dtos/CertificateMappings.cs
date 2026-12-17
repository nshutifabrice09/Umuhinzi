using Umuhinzi.Models;

namespace Umuhinzi.Dtos;

public static class CertificateMappings
{
    public static CertificateResponse ToResponse(this Certificate certificate) => new(
        certificate.Id,
        certificate.Title,
        certificate.IssuingOrganization,
        certificate.IssuedDate,
        certificate.ExpiryDate,
        certificate.DocumentUrl,
        certificate.FarmId,
        certificate.Farm?.Name
        );

}