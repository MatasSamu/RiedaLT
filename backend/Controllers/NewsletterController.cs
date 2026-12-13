using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

/// <summary>
/// AKD control class "Naujienlaiškio kūrimo valdiklis".
/// Naujienlaiškius mato visi naudotojai, kurti, redaguoti ir šalinti gali tik
/// administratorius (panaudojimo atvejis "Sukurti naujienlaiškį").
/// </summary>
[ApiController]
[Authorize(Roles = "admin")]
[Route("api/newsletters")]
public sealed class NewsletterController(NewsletterService newsletters)
    : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<NewsletterResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await newsletters.GetAllAsync(cancellationToken));
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var newsletter = await newsletters.GetAsync(id, cancellationToken);
        return newsletter is null
            ? NotFound(new { message = "Naujienlaiškis nerastas." })
            : Ok(newsletter);
    }

    // 3: Įvesti naujienlaiškio duomenis
    [HttpPost]
    public async Task<IActionResult> Create(
        CreateNewsletterRequest request,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var administratorId))
        {
            return Unauthorized();
        }

        // 4: Tikrinti naujienlaiškio duomenų formatą
        var errors = NewsletterService.ValidateFormat(request);
        if (errors.Count > 0)
            return InvalidData(errors); // 8: Neteisingi naujienlaiškio duomenys

        // 5–6: Išsaugoti naujienlaiškį ir grąžinti jo ID
        var id = await newsletters.SaveAsync(
            request,
            administratorId,
            cancellationToken);

        var newsletter = await newsletters.GetAsync(id, cancellationToken);

        // 7: Pateikti sukurtą naujienlaiškį ir sėkmės pranešimą
        return CreatedAtAction(
            nameof(GetById),
            new { id },
            new
            {
                message = "Naujienlaiškis sėkmingai sukurtas.",
                newsletter
            });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        CreateNewsletterRequest request,
        CancellationToken cancellationToken)
    {
        var errors = NewsletterService.ValidateFormat(request);
        if (errors.Count > 0)
            return InvalidData(errors);

        if (!await newsletters.UpdateAsync(id, request, cancellationToken))
            return NotFound(new { message = "Naujienlaiškis nerastas." });

        return Ok(new
        {
            message = "Naujienlaiškis sėkmingai atnaujintas.",
            newsletter = await newsletters.GetAsync(id, cancellationToken)
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        return await newsletters.DeleteAsync(id, cancellationToken)
            ? Ok(new { message = "Naujienlaiškis sėkmingai pašalintas." })
            : NotFound(new { message = "Naujienlaiškis nerastas." });
    }

    private BadRequestObjectResult InvalidData(IReadOnlyList<string> errors) =>
        BadRequest(new
        {
            message = "Neteisingi naujienlaiškio duomenys. " +
                string.Join(" ", errors),
            errors
        });
}
