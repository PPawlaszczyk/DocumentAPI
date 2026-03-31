using DocumentAPI.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace DocumentAPI.Application.DTOs;

public record DocumentCreateDto(
    [Required, MaxLength(100)] string DescriptiveNo,
    DocumentKind Kind,
    [Required, MinLength(1)] List<DocumentItemDto> Items
);
