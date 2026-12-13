using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

/// <summary>
/// AKD control class "Ataskaitų generavimo valdiklis".
/// Use case "Generuoti ataskaitas" (administrator only).
/// </summary>
[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/reports/generation")]
public sealed class ReportGenerationController(
    ReportGenerationService reportGeneration
) : ControllerBase
{
    // 1: Atidaryti ataskaitos generavimo formą
    // 2: Pateikti ataskaitos generavimo formą
    [HttpGet("form")]
    public async Task<ActionResult<ReportGenerationFormResponse>> GetForm(
        CancellationToken cancellationToken)
    {
        return Ok(await reportGeneration.GetFormAsync(cancellationToken));
    }

    // 3: Pasirinkti ataskaitos tipą, laikotarpį ir filtrus
    [HttpPost]
    public async Task<IActionResult> Generate(
        GenerateReportRequest request,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var administratorId))
        {
            return Unauthorized();
        }

        // 4: Tikrinti ataskaitos generavimo parametrus
        var (parameters, errors) = await reportGeneration
            .ValidateParametersAsync(request, cancellationToken);

        if (parameters is null)
        {
            return BadRequest(new
            {
                message = string.Join(" ", errors),
                errors
            });
        }

        // alt [Parametrai tinkami] 5–15
        var result = await reportGeneration.GenerateAsync(
            parameters,
            administratorId,
            cancellationToken);

        if (result.Status == ReportGenerationStatus.NoData)
        {
            // 15: Pranešti, kad duomenų nerasta
            return NotFound(new
            {
                message = "Pasirinktam laikotarpiui ir filtrams duomenų nerasta. Ataskaita nesugeneruota."
            });
        }

        // 14: Pateikti sugeneruotą ataskaitą
        return Ok(result.Report);
    }
}
