
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Services;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            string.IsNullOrWhiteSpace(request.LastName) ||
            string.IsNullOrWhiteSpace(request.Email) ||
            string.IsNullOrWhiteSpace(request.Phone))
        {
            return BadRequest(new
            {
                message = "Užpildykite visus privalomus laukus."
            });
        }

        if (request.BirthDate == default ||
            request.BirthDate >= DateOnly.FromDateTime(DateTime.Today))
        {
            return BadRequest(new
            {
                message = "Įveskite galiojančią gimimo datą."
            });
        }

        var created = await _authService.RegisterAsync(
            request,
            cancellationToken);

        if (!created)
        {
            return Conflict(new
            {
                message = "Naudotojas su šiuo el. pašto adresu jau užregistruotas."
            });
        }

        return Ok(new { message = "Registracija sėkminga." });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginRequest request)
    {
        var user = await _authService.LoginAsync(request);

        if (user == null)
        {
            return Unauthorized(new
            {
                message =
                    "Neteisingas el. paštas arba slaptažodis."
            });
        }

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            AuthService.CreatePrincipal(user));

        return Ok(user);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        return Ok(new LoginResponse
        {
            Id = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier)!),

            FirstName = User.FindFirstValue(
                ClaimTypes.GivenName) ?? "",

            LastName = User.FindFirstValue(
                ClaimTypes.Surname) ?? "",

            Email = User.FindFirstValue(
                ClaimTypes.Email) ?? "",

            Role = User.FindFirstValue(
                ClaimTypes.Role) ?? ""
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return Ok(new
        {
            message = "Sėkmingai atsijungta."
        });
    }
}