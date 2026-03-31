using DocumentAPI.Domain.Entities;

namespace DocumentAPI.Domain.Interfaces;

public interface IDocumentRepository
{
    Task<List<Document>> GetAllAsync();
    Task<Document?> GetByIdAsync(Guid id);
    Task AddAsync(Document document);
    Task<List<Document>> GetNonIntegratedAsync();
}
