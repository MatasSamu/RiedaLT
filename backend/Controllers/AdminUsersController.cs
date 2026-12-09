using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Authorize(Roles = "admin")]
[Route("api/admin/users")]
public sealed class AdminUsersController(
    IAdminUsersService adminUsers
) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<AdminUserResponse>>(
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<AdminUserResponse>>> GetAll(
        CancellationToken cancellationToken)
    {
        return Ok(await adminUsers.GetAllAsync(cancellationToken));
    }

    [HttpPut("employees/{id:int}/role")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateEmployeeRole(
        int id,
        UpdateEmployeeRoleRequest request,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var currentAdminId))
        {
            return Unauthorized();
        }

        var result = await adminUsers.UpdateEmployeeRoleAsync(
            id,
            request.Role,
            currentAdminId,
            cancellationToken);

        return result switch
        {
            AdminUserRoleUpdateResult.Updated => NoContent(),
            AdminUserRoleUpdateResult.NotFound =>
                NotFound(new { message = "Darbuotojas nerastas." }),
            AdminUserRoleUpdateResult.CannotChangeOwnRole =>
                Conflict(new
                {
                    message = "Negalite pakeisti savo administratoriaus rolės."
                }),
            AdminUserRoleUpdateResult.InvalidRole =>
                BadRequest(new { message = "Pasirinkta neteisinga rolė." }),
            _ => Conflict(new
            {
                message =
                    "Pasirinkta rolė nerasta duomenų bazėje."
            })
        };
    }
}
