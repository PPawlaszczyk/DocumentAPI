using DocumentAPI.Application.DTOs;

namespace DocumentAPI.Application.Interfaces;

public interface IDocumentService
{
    Task<List<DocumentDto>> GetDocumentsAsync();
    Task<DocumentDto?> GetDocumentByIdAsync(Guid id);
    Task<DocumentDto> CreateDocumentAsync(DocumentCreateDto createDto);
    Task<DocumentDto> UpdateDocumentAsync(Guid id, DocumentUpdateDto updateDto);
    Task<List<AggregatedIntegrationDto>> GetAggregatedDataForIntegratorAsync();
}
