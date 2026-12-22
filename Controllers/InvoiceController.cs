using InvoiceApi.Data;
using InvoiceApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApi.Controllers;

[ApiController]
[Route("api")]
public class InvoiceController : ControllerBase
{
    private readonly ShopBridgeDbContext _db;
    private readonly ILogger<InvoiceController> _logger;

    public InvoiceController(ShopBridgeDbContext db, ILogger<InvoiceController> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// Returns every invoice with item count and total. Use this when more than one customer invoice exists.
    /// </summary>
    [HttpGet("invoices")]
    [ProducesResponseType(typeof(IEnumerable<InvoiceSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IEnumerable<InvoiceSummaryDto>>> GetInvoices()
    {
        var invoices = await _db.Invoices
            .AsNoTracking()
            .Include(i => i.Items)
            .OrderBy(i => i.InvoiceID)
            .ToListAsync();

        var result = invoices.Select(MapSummary).ToList();
        return Ok(result);
    }

    /// <summary>
    /// Returns the first invoice. Kept so existing clients that call GET /api/invoice continue to work.
    /// </summary>
    [HttpGet("invoice")]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<InvoiceDto>> GetInvoice()
    {
        var invoice = await _db.Invoices
            .AsNoTracking()
            .Include(i => i.Items)
            .OrderBy(i => i.InvoiceID)
            .FirstOrDefaultAsync();

        if (invoice is null)
        {
            return NotFound(CreateProblem(StatusCodes.Status404NotFound, "No invoice found", "The database does not contain any invoices."));
        }

        return Ok(MapInvoice(invoice));
    }

    /// <summary>
    /// Returns one invoice by id, including every line item and the total.
    /// </summary>
    [HttpGet("invoice/{id:int}")]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<InvoiceDto>> GetInvoiceById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(CreateProblem(StatusCodes.Status400BadRequest, "Invalid invoice id", "Invoice id must be greater than zero."));
        }

        var invoice = await _db.Invoices
            .AsNoTracking()
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.InvoiceID == id);

        if (invoice is null)
        {
            _logger.LogInformation("Invoice {InvoiceId} was not found.", id);
            return NotFound(CreateProblem(StatusCodes.Status404NotFound, "Invoice not found", $"No invoice exists with id {id}."));
        }

        return Ok(MapInvoice(invoice));
    }

    private static InvoiceSummaryDto MapSummary(Invoice invoice)
    {
        var items = invoice.Items ?? Array.Empty<InvoiceItem>();
        return new InvoiceSummaryDto
        {
            InvoiceId = invoice.InvoiceID,
            CustomerName = invoice.CustomerName ?? string.Empty,
            ItemCount = items.Count,
            Total = items.Sum(item => item.Price ?? 0m)
        };
    }

    private static InvoiceDto MapInvoice(Invoice invoice)
    {
        var items = (invoice.Items ?? Array.Empty<InvoiceItem>())
            .OrderBy(item => item.ItemID)
            .Select(item => new InvoiceItemDto
            {
                ItemId = item.ItemID,
                Name = item.Name ?? string.Empty,
                Price = item.Price ?? 0m
            })
            .ToList();

        return new InvoiceDto
        {
            InvoiceId = invoice.InvoiceID,
            CustomerName = invoice.CustomerName ?? string.Empty,
            Items = items,
            Total = items.Sum(item => item.Price)
        };
    }

    private static ProblemDetails CreateProblem(int status, string title, string detail)
    {
        return new ProblemDetails
        {
            Status = status,
            Title = title,
            Detail = detail
        };
    }
}
