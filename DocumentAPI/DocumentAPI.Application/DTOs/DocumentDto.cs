using DocumentAPI.Domain.Enums;

namespace DocumentAPI.Application.DTOs;

public record DocumentDto(
    Guid Id,
    string DescriptiveNo,
    DocumentKind Kind,
    DateTime Created,
    DateTime? LastIntegrated,
    long RowVersion,
    List<DocumentItemDto> Items
);
