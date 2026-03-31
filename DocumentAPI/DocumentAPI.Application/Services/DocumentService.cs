using DocumentAPI.Application.DTOs;
using DocumentAPI.Application.Exceptions;
using DocumentAPI.Application.Extensions;
using DocumentAPI.Application.Interfaces;
using DocumentAPI.Domain.Entities;
using DocumentAPI.Domain.Exceptions;
using DocumentAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentAPI.Application.Services;

public class DocumentService(IDocumentRepository documentRepository, IUnitOfWork unitOfWork) : IDocumentService
{
    public async Task<List<DocumentDto>> GetDocumentsAsync()
    {
        var docs = await documentRepository.GetAllAsync();
        return docs.Select(d => d.MapToDto()).ToList();
    }

    public async Task<DocumentDto?> GetDocumentByIdAsync(Guid id)
    {
        var doc = await documentRepository.GetByIdAsync(id);
        return doc?.MapToDto();
    }

    public async Task<DocumentDto> CreateDocumentAsync(DocumentCreateDto createDto)
    {
        await unitOfWork.BeginTransactionAsync();
        try
        {
            var doc = new Document(createDto.DescriptiveNo, createDto.Kind);

            foreach (var item in createDto.Items)
            {
                doc.AddItem(item.ArticleName, item.TaxRate, item.NetValue);
            }

            doc.Validate();
            await documentRepository.AddAsync(doc);
            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();

            return doc.MapToDto();
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<DocumentDto> UpdateDocumentAsync(Guid id, DocumentUpdateDto updateDto)
    {
        var doc = await documentRepository.GetByIdAsync(id)
            ?? throw new DocumentNotFoundException(id);

        if (doc.RowVersion != updateDto.RowVersion)
            throw new DocumentConcurrencyException();


        if (doc.IsIntegrated)
            throw new DocumentIntegratedException();


        await unitOfWork.BeginTransactionAsync();
        try
        {
            var existingItemIds = doc.Items.Select(i => i.Id).ToHashSet();
            var incomingItemIds = updateDto.Items
                .Where(i => i.Id.HasValue)
                .Select(i => i.Id!.Value)
                .ToHashSet();

            foreach (var existingId in existingItemIds)
            {
                if (!incomingItemIds.Contains(existingId))
                    doc.RemoveItem(existingId);
            }

            foreach (var itemDto in updateDto.Items)
            {
                if (!itemDto.Id.HasValue)
                {
                    doc.AddItem(itemDto.ArticleName, itemDto.TaxRate, itemDto.NetValue);
                }
                else
                {
                    doc.UpdateItem(itemDto.Id.Value, itemDto.ArticleName, itemDto.TaxRate, itemDto.NetValue);
                }
            }
            doc.IncrementVersion();
            doc.Validate();

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();

            return doc.MapToDto();
        }
        catch (DbUpdateConcurrencyException)
        {
            await unitOfWork.RollbackTransactionAsync();
            throw new DocumentDatabaseConcurrencyException();
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<List<AggregatedIntegrationDto>> GetAggregatedDataForIntegratorAsync()
    {
        await unitOfWork.BeginTransactionAsync();
        try
        {
            var docs = await documentRepository.GetNonIntegratedAsync();

            if (!docs.Any())
            {
                await unitOfWork.CommitTransactionAsync();
                return new List<AggregatedIntegrationDto>();
            }

            var aggregated = docs
                .SelectMany(d => d.Items.Select(i => new { d.Kind, i.TaxRate, i.NetValue }))
                .GroupBy(x => new { x.Kind, x.TaxRate })
                .Select(g => new AggregatedIntegrationDto(
                    g.Key.Kind,
                    g.Key.TaxRate,
                    g.Sum(x => x.NetValue)
                ))
                .ToList();

            foreach (var doc in docs)
            {
                doc.MarkAsIntegrated();
            }

            await unitOfWork.SaveChangesAsync();
            await unitOfWork.CommitTransactionAsync();

            return aggregated;
        }
        catch
        {
            await unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

}
