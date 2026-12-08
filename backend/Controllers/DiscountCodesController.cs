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

    /// <summary>Deactivates a discount code without deleting its history.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deactivate(
        int id,
        CancellationToken cancellationToken)
    {
        var deactivated = await discountCodes.DeactivateAsync(
            id,
            cancellationToken);

        return deactivated
            ? NoContent()
            : NotFound(new { message = "Nuolaidos kodas nerastas." });
    }

    /// <summary>
    /// Permanently deletes a discount code only when it has no payment history.
    /// </summary>
    [HttpDelete("{id:int}/permanent")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DeletePermanently(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await discountCodes.DeletePermanentlyAsync(
            id,
            cancellationToken);

        return result switch
        {
            DiscountCodeDeleteResult.Deleted => NoContent(),
            DiscountCodeDeleteResult.NotFound =>
                NotFound(new { message = "Nuolaidos kodas nerastas." }),
            _ => Conflict(new
            {
                message =
                    "Panaudoto kodo ištrinti negalima, nes jis susietas su mokėjimų istorija. Kodą galima išjungti."
            })
        };
    }
}
