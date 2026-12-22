using InvoiceApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    private readonly ShopBridgeDbContext _db;

    public HealthController(ShopBridgeDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Confirms the API is running and can connect to ShopBridgeDb.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetHealth()
    {
        try
        {
            var canConnect = await _db.Database.CanConnectAsync();
            if (!canConnect)
            {
                return DatabaseUnavailable();
            }
        }
        catch (Exception)
        {
            return DatabaseUnavailable();
        }

        return Ok(new { status = "Healthy", database = "ShopBridgeDb" });
    }

    private static ObjectResult DatabaseUnavailable()
    {
        return new ObjectResult(new ProblemDetails
        {
            Status = StatusCodes.Status503ServiceUnavailable,
            Title = "Database unavailable",
            Detail = "The API could not connect to ShopBridgeDb."
        })
        {
            StatusCode = StatusCodes.Status503ServiceUnavailable
        };
    }
}
