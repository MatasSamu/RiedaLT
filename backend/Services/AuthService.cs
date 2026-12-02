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