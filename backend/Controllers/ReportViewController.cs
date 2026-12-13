using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

/// <summary>
/// AKD control class "Ataskaitų peržiūros valdiklis".
/// Use case "Peržiūrėti ataskaitas" (administrator only).
/// </summary>
[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/reports")]
public sealed class ReportViewController(ReportViewService reportView)
    : ControllerBase
{
    // 1: Atidaryti ataskaitų sąrašą
    // 4: Pateikti ataskaitų sąrašą / 9: Pateikti pranešimą: ataskaitų nėra
    [HttpGet]
    public async Task<IActionResult> GetList(
        CancellationToken cancellationToken)
    {
        var reports = await reportView.GetListAsync(cancellationToken);

        return Ok(new
        {
            reports,
            message = reports.Count == 0 ? "Ataskaitų nėra." : null
        });
    }

    // 5: Pasirinkti ataskaitą peržiūrai
    // 8: Pateikti pasirinktos ataskaitos informaciją
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReportDetailsResponse>> GetDetails(
        int id,
        CancellationToken cancellationToken)
    {
        var report = await reportView.GetDetailsAsync(id, cancellationToken);

        return report is null
            ? NotFound(new { message = "Ataskaita nerasta." })
            : Ok(report);
    }
}
