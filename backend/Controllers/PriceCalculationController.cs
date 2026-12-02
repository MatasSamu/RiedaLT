using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/pricing")]
public class PriceCalculationController : ControllerBase
{
    private readonly PriceCalculationService _priceService;
    private readonly RiedaLtContext _db;

    public PriceCalculationController(
        PriceCalculationService priceService,
        RiedaLtContext db)
    {
        _priceService = priceService;
        _db = db;
    }

    [HttpGet("services")]
    public async Task<IActionResult> GetServices()
    {
        var services = await _db.Set<Paslauga>()
            .AsNoTracking()
            .OrderBy(s => s.IdPaslauga)
            .ToListAsync();

        var result = services.Select(service =>
        {
            var rule = AdditionalServiceRules.GetRule(
                service.Pavadinimas
            );

            return new
            {
                Id = service.IdPaslauga,
                Name = service.Pavadinimas,
                Price = service.Kaina,
                Description = rule.Description,
                MaxQuantity = rule.MaxQuantity
            };
        });

        return Ok(result);
    }

    [HttpPost("calculate")]
    public async Task<IActionResult> Calculate(
        PriceCalculationRequest request)
    {
        try
        {
            var result =
                await _priceService.CalculateAsync(request);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }
}