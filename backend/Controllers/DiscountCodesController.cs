using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/discount-codes")]
public sealed class DiscountCodesController(
    IDiscountCodeService discountCodes
) : ControllerBase
{
    /// <summary>Returns all discount codes, including inactive codes.</summary>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<DiscountCodeResponse>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<DiscountCodeResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await discountCodes.GetAllAsync(cancellationToken));
    }

    /// <summary>Returns one discount code.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<DiscountCodeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DiscountCodeResponse>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var code = await discountCodes.GetByIdAsync(id, cancellationToken);
        return code is null
            ? NotFound(new { message = "Nuolaidos kodas nerastas." })
            : Ok(code);
    }

    /// <summary>Generates and stores a new discount code.</summary>
    [HttpPost]
    [ProducesResponseType<DiscountCodeResponse>(
        StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DiscountCodeResponse>> Create(
        CreateDiscountCodeRequest request,
        CancellationToken cancellationToken)
    {
        var employeeIdValue = User.FindFirstValue(
            ClaimTypes.NameIdentifier);
        if (!int.TryParse(employeeIdValue, out var employeeId))
            return Unauthorized();

        try
        {
            var code = await discountCodes.CreateAsync(
                employeeId,
                request,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = code.Id },
                code);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new { message = exception.Message });
        }
    }
}
