using DocumentAPI.Application.DTOs;
using DocumentAPI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentAPI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "Integrator")]
public class IntegratorController(IDocumentService documentService) : ControllerBase
{

    [HttpGet("aggregate")]
    public async Task<ActionResult<List<AggregatedIntegrationDto>>> GetAggregatedData()
    {
        var result = await documentService.GetAggregatedDataForIntegratorAsync();
        return Ok(result);
    }
}
