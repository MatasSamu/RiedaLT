using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

public class AuthService
{
    private readonly RiedaLtContext _db;

    public AuthService(RiedaLtContext db)
    {
        _db = db;
    }

    /// <summary>Builds the cookie principal for a signed-in user.</summary>
    public static ClaimsPrincipal CreatePrincipal(LoginResponse user)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        return new ClaimsPrincipal(new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme));
    }

    public async Task<bool> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var customerEmailExists = await _db.Set<Klientas>()
            .AnyAsync(
                customer => customer.ElPaštas.ToLower() == email,
                cancellationToken);
        var employeeEmailExists = await _db.Set<Darbuotojas>()
            .AnyAsync(
                employee => employee.Elpaštas.ToLower() == email,
                cancellationToken);

        if (customerEmailExists || employeeEmailExists)
        {
            return false;
        }

        var customer = new Klientas
        {
            Vardas = request.FirstName.Trim(),
            Pavardė = request.LastName.Trim(),
            ElPaštas = email,
            Telefonas = request.Phone.Trim(),
            GimimoData = request.BirthDate.ToDateTime(TimeOnly.MinValue)
        };
        customer.SlaptažodžioMaiša =
            new PasswordHasher<Klientas>().HashPassword(
                customer,
                request.Password);

        _db.Set<Klientas>().Add(customer);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request)
    {
        string email = request.Email.Trim().ToLower();

        var klientas = await _db.Set<Klientas>()
            .FirstOrDefaultAsync(k =>
                k.ElPaštas.ToLower() == email);

        if (klientas != null)
        {
            if (string.IsNullOrEmpty(
                klientas.SlaptažodžioMaiša))
            {
                return null;
            }

            var hasher = new PasswordHasher<Klientas>();

            var result = hasher.VerifyHashedPassword(
                klientas,
                klientas.SlaptažodžioMaiša,
                request.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return new LoginResponse
            {
                Id = klientas.IdKlientas,
                FirstName = klientas.Vardas,
                LastName = klientas.Pavardė,
                Email = klientas.ElPaštas,
                Role = "customer"
            };
        }

        var darbuotojas = await _db.Set<Darbuotojas>()
            .Include(d => d.PareigosNavigation)
            .FirstOrDefaultAsync(d =>
                d.Elpaštas.ToLower() == email);

        if (darbuotojas == null ||
            string.IsNullOrEmpty(
                darbuotojas.SlaptažodžioMaiša))
        {
            return null;
        }

        var employeeHasher =
            new PasswordHasher<Darbuotojas>();

        var employeeResult =
            employeeHasher.VerifyHashedPassword(
                darbuotojas,
                darbuotojas.SlaptažodžioMaiša,
                request.Password);

        if (employeeResult ==
            PasswordVerificationResult.Failed)
        {
            return null;
        }

        return new LoginResponse
        {
            Id = darbuotojas.IdDarbuotojas,
            FirstName = darbuotojas.Vardas,
            LastName = darbuotojas.Pavardė,
            Email = darbuotojas.Elpaštas,
            Role = darbuotojas.PareigosNavigation.Name
                .Equals("Administratorius",
                    StringComparison.OrdinalIgnoreCase)
                ? "admin"
                : "employee"
        };
    }
}