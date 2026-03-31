using System.ComponentModel.DataAnnotations;

namespace DocumentAPI.Application.DTOs;

public record DocumentUpdateDto(
    [Required] long RowVersion,
    [Required, MinLength(1)] List<DocumentItemUpdateDto> Items
);
