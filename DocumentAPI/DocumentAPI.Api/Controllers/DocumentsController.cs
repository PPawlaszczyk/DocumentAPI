using DocumentAPI.Application.DTOs;
using DocumentAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAPI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "LocalClient")]
public class DocumentsController(IDocumentService documentService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DocumentDto>>> GetList()
    {
        return Ok(await documentService.GetDocumentsAsync());
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<DocumentDto>> GetById(Guid id)
    {
        var doc = await documentService.GetDocumentByIdAsync(id);
        if (doc == null) return NotFound();
        return Ok(doc);
    }

    [HttpPost]
    public async Task<ActionResult<DocumentDto>> Create(DocumentCreateDto createDto)
    {
        var doc = await documentService.CreateDocumentAsync(createDto);
        return CreatedAtAction(nameof(GetById), new { id = doc.Id }, doc);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<DocumentDto>> Update(Guid id, DocumentUpdateDto updateDto)
    {
        var doc = await documentService.UpdateDocumentAsync(id, updateDto);
        return Ok(doc);
    }

    [HttpGet("{id:guid}/integration-status")]
    public async Task<ActionResult> GetIntegrationStatus(Guid id)
    {
        var doc = await documentService.GetDocumentByIdAsync(id);
        if (doc == null) return NotFound();

        return Ok(new
        {
            IsIntegrated = doc.LastIntegrated.HasValue,
            Integrated = doc.LastIntegrated
        });
    }
}
