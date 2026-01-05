using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuotationService.Application.Dto.Request;
using QuotationService.Application.Dto.Response;
using QuotationService.Application.UseCase;

namespace QuotationService.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class QuotationController : ControllerBase
{
    private readonly CreateQuotationUseCase _createQuotationUseCase;
    private readonly UpdateQuotationUseCase _updateQuotationUseCase;
    private readonly DeleteQuotationUseCase _deleteQuotationUseCase;
    private readonly GetQuotationUseCase _getQuotationUseCase;
    private readonly GetAllQuotationUseCase _allQuotationUseCase;
    private readonly ApproveQuotationUseCase _approveQuotationUseCase;

    public QuotationController(CreateQuotationUseCase createQuotationUseCase, UpdateQuotationUseCase updateQuotationUseCase,
        DeleteQuotationUseCase deleteQuotationUseCase, GetQuotationUseCase getQuotationUseCase,
        GetAllQuotationUseCase allQuotationUseCase, ApproveQuotationUseCase approveQuotationUseCase)
    {
        _createQuotationUseCase = createQuotationUseCase;
        _updateQuotationUseCase = updateQuotationUseCase;
        _deleteQuotationUseCase = deleteQuotationUseCase;
        _getQuotationUseCase = getQuotationUseCase;
        _allQuotationUseCase = allQuotationUseCase;
        _approveQuotationUseCase = approveQuotationUseCase;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<QuotationResponse>> GetById(string id)
    {
        var response = await _getQuotationUseCase.ExecuteAsync(id);
        return Ok(response);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<QuotationResponse>>> GetAll()
    {
        var response = await _allQuotationUseCase.ExecuteAsync();
        return Ok(response);
    }

    [HttpPost]
    public async Task<ActionResult<QuotationResponse>> CreateQuotation([FromBody] CreateQuotationRequest request)
    {
        var response = await _createQuotationUseCase.ExecuteAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<QuotationResponse>> UpdateQuotation([FromBody] UpdateQuotationRequest request, string id)
    {
        var response = await _updateQuotationUseCase.ExecuteAsync(id, request);
        return Ok(response);
    }

    [HttpPut("{id}/approve")]
    public async Task<IActionResult> ApproveQuotation(string id)
    {
        await _approveQuotationUseCase.ExecuteAsync(id);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuotation(string id)
    {
        await _deleteQuotationUseCase.ExecuteAsync(id);
        return NoContent();
    }
    
}