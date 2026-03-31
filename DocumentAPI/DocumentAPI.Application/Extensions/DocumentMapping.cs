using DocumentAPI.Application.DTOs;
using DocumentAPI.Domain.Entities;

namespace DocumentAPI.Application.Extensions;

public static class DocumentMapping
{
    public static DocumentDto MapToDto(this Document doc)
    {
        return new DocumentDto(
            doc.Id,
            doc.DescriptiveNo,
            doc.Kind,
            doc.Created,
            doc.LastIntegrated,
            doc.RowVersion,
            doc.Items.Select(i => i.MapItemToDto()).ToList()
        );
    }

    public static DocumentItemDto MapItemToDto(this DocumentItem item)
    {
        return new DocumentItemDto(
            item.Id,
            item.ArticleName,
            item.TaxRate,
            item.NetValue
        );
    }
}
