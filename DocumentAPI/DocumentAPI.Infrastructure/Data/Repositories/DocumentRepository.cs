using DocumentAPI.Domain.Entities;
using DocumentAPI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentAPI.Infrastructure.Persistence.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly DocumentDbContext _context;

    public DocumentRepository(DocumentDbContext context)
    {
        _context = context;
    }

    public async Task<List<Document>> GetAllAsync()
    {
        return await _context.Documents
            .Include(d => d.Items)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Document?> GetByIdAsync(Guid id)
    {
        return await _context.Documents
            .Include(d => d.Items)
            .FirstOrDefaultAsync(d => d.Id == id);
    }

    public async Task AddAsync(Document document)
    {
        await _context.Documents.AddAsync(document);
    }

    public async Task<List<Document>> GetNonIntegratedAsync()
    {
        return await _context.Documents
            .Include(d => d.Items)
            .Where(d => d.LastIntegrated == null)
            .ToListAsync();
    }
}
