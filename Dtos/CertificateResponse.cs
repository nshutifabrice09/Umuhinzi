namespace Umuhinzi.Dtos;

public record CertificateResponse(
    long Id,
    string Title,
    string IssuingOrganization,
    DateOnly IssuedDate,
    DateOnly? ExpiryDate,
    string? DocumentUrl,
    long? FarmId,
    string? FarmName);