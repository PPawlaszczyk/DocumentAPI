using System.ComponentModel.DataAnnotations;

namespace DocumentAPI.Application.DTOs;

public record DocumentItemDto(
    Guid? Id,
    [Required, MaxLength(200)] string ArticleName,
    [Range(0, 100)] decimal TaxRate,
    decimal NetValue
);
