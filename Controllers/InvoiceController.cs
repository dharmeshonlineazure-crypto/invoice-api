using InvoiceApi.Data;
using InvoiceApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly ShopBridgeDbContext _db;

    public InvoiceController(ShopBridgeDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Returns the first invoice with its line items and total.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(InvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InvoiceDto>> GetInvoice()
    {
        var invoice = await _db.Invoices
            .Include(i => i.Items)
            .OrderBy(i => i.InvoiceID)
            .FirstOrDefaultAsync();

        if (invoice is null)
        {
            return NotFound("No invoice found");
        }

        var items = invoice.Items
            .OrderBy(item => item.ItemID)
            .Select(item => new InvoiceItemDto
            {
                Name = item.Name ?? string.Empty,
                Price = item.Price ?? 0m
            })
            .ToList();

        var dto = new InvoiceDto
        {
            InvoiceId = invoice.InvoiceID,
            CustomerName = invoice.CustomerName ?? string.Empty,
            Items = items,
            Total = items.Sum(item => item.Price)
        };

        return Ok(dto);
    }
}
