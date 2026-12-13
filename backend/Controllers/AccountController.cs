using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

/// <summary>
/// AKD control class "Paskyros valdiklis".
/// Used by the "Paskyros valdymo langas" for the use cases
/// "Redaguoti paskyrą" (any signed-in IS user, own account; administrator –
/// any account) and "Šalinti paskyrą" (administrator, other users' accounts only).
/// </summary>
[ApiController]
[Authorize]
[Route("api/account")]
public sealed class AccountController(AccountService accounts) : ControllerBase
{
    /// <summary>Returns the signed-in user's own account.</summary>
    [HttpGet]
    public Task<IActionResult> GetOwn(CancellationToken cancellationToken)
    {
        var current = GetCurrentUser();
        return current is null
            ? Task.FromResult<IActionResult>(Unauthorized())
            : Get(current.Value.UserType, current.Value.Id, cancellationToken);
    }

    // Redaguoti paskyrą 2–4 / Šalinti paskyrą 1–2
    [HttpGet("{userType}/{id:int}")]
    public async Task<IActionResult> Get(
        string userType,
        int id,
        CancellationToken cancellationToken)
    {
        var current = GetCurrentUser();
        if (current is null)
            return Unauthorized();

        if (!CanManage(current.Value, userType, id))
            return Forbid();

        var account = await accounts.GetAccountAsync(
            userType,
            id,
            IsSelf(current.Value, userType, id),
            cancellationToken);

        return account is null
            ? NotFound(new { message = "Paskyra nerasta." })
            : Ok(account);
    }

    // Redaguoti paskyrą 5–10
    [HttpPut("{userType}/{id:int}")]
    public async Task<IActionResult> Update(
        string userType,
        int id,
        UpdateAccountRequest request,
        CancellationToken cancellationToken)
    {
        var current = GetCurrentUser();
        if (current is null)
            return Unauthorized();

        if (!CanManage(current.Value, userType, id))
            return Forbid();

        // 6: Tikrinti pakeistų duomenų formatą
        var errors = AccountService.ValidateFormat(request, userType);
        if (errors.Count > 0)
        {
            // 10: Siųsti klaidos pranešimą
            return BadRequest(new
            {
                message = string.Join(" ", errors),
                errors
            });
        }

        var isSelf = IsSelf(current.Value, userType, id);

        // 7–8: Išsaugoti pakeistus duomenis ir patvirtinti atnaujinimą
        var result = await accounts.UpdateAsync(
            userType,
            id,
            request,
            isSelf,
            cancellationToken);

        switch (result.Status)
        {
            case AccountUpdateStatus.NotFound:
                return NotFound(new { message = "Paskyra nerasta." });
            case AccountUpdateStatus.EmailTaken:
                return Conflict(new
                {
                    message = "Šis el. pašto adresas jau naudojamas kitos paskyros."
                });
        }

        var account = result.Account!;

        if (isSelf)
        {
            // Keep the session claims (name, e-mail) in step with the saved data.
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                AuthService.CreatePrincipal(new LoginResponse
                {
                    Id = account.Id,
                    FirstName = account.FirstName,
                    LastName = account.LastName,
                    Email = account.Email,
                    Role = account.Role
                }));
        }

        // 9: Pateikti pranešimą apie sėkmingai atnaujintą paskyrą
        return Ok(new
        {
            message = "Paskyra sėkmingai atnaujinta.",
            account
        });
    }

    // Šalinti paskyrą 5–9
    [Authorize(Roles = "admin")]
    [HttpDelete("{userType}/{id:int}")]
    public async Task<IActionResult> Delete(
        string userType,
        int id,
        CancellationToken cancellationToken)
    {
        var current = GetCurrentUser();
        if (current is null)
            return Unauthorized();

        // Administratorius gali šalinti tik kitų naudotojų paskyras.
        if (IsSelf(current.Value, userType, id))
        {
            return Conflict(new
            {
                message = "Savo paskyros pašalinti negalima."
            });
        }

        // 6–7: Pašalinti naudotojo paskyrą ir patvirtinti pašalinimą
        var result = await accounts.DeleteAsync(userType, id, cancellationToken);

        if (result == AccountDeleteResult.NotFound)
            return NotFound(new { message = "Paskyra nerasta." });

        // 8: Užbaigti naudotojo prisijungimo sesiją – pašalinto naudotojo
        // slapukas atmetamas kitos jo užklausos metu
        // (žr. OnValidatePrincipal, Program.cs).

        // 9: Pateikti paskyros pašalinimo pranešimą
        return Ok(new { message = "Paskyra sėkmingai pašalinta." });
    }

    private (int Id, string UserType, string Role)? GetCurrentUser()
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var id))
        {
            return null;
        }

        var role = User.FindFirstValue(ClaimTypes.Role) ?? "";
        return (id, AccountService.UserTypeFromRole(role), role);
    }

    private static bool IsSelf(
        (int Id, string UserType, string Role) current,
        string userType,
        int id) =>
        current.UserType == userType && current.Id == id;

    /// <summary>
    /// Customers and employees may manage only their own account,
    /// the administrator may manage any account.
    /// </summary>
    private static bool CanManage(
        (int Id, string UserType, string Role) current,
        string userType,
        int id) =>
        current.Role == "admin" || IsSelf(current, userType, id);
}
