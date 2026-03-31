using DocumentAPI.Domain.Enums;

namespace DocumentAPI.Application.DTOs;

public record AggregatedIntegrationDto(
    DocumentKind Kind,
    decimal TaxRate,
    decimal TotalNetValue
);
