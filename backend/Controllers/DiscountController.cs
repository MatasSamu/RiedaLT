using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Authorize(Roles = "customer")]
[Route("api/reservations/{id:int}/discount")]
public class DiscountsController(RiedaLtContext db) : ControllerBase
{
    public record DiscountRequest(string? Code);

    [HttpPost]
    public async Task<IActionResult> Preview(
        int id,
        DiscountRequest request,
        CancellationToken cancellationToken)
    {
        var clientId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var reservation = await db.Set<Rezervacija>()
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                r.IdRezervacija == id &&
                r.FkKlientasidKlientas == clientId,
                cancellationToken
            );

        if (reservation is null)
            return NotFound(new
            {
                message = "Rezervacija nerasta."
            });

        if (reservation.Būsena != 5 ||
            reservation.Pradžia < DateTime.Today)
            return Conflict(new
            {
                message = "Šiai rezervacijai nuolaidos taikyti negalima."
            });

        var code = request.Code?.Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(code) || code.Length > 255)
            return BadRequest(new
            {
                message = "Įveskite tinkamą nuolaidos kodą."
            });

        var matches = await db.Set<NuolaidosKodas>()
            .AsNoTracking()
            .Where(d => d.Kodas == code)
            .Take(2)
            .ToListAsync(cancellationToken);

        if (matches.Count != 1)
            return BadRequest(new
            {
                message = "Nuolaidos kodas nerastas arba nėra unikalus."
            });

        var discount = matches[0];
        var today = DateTime.Today;

        if (!discount.Aktyvus ||
            today < discount.GaliojimoPradžia.Date ||
            today > discount.GaliojimoPabaiga.Date)
            return BadRequest(new
            {
                message = "Nuolaidos kodas negalioja."
            });

        if (discount.Tipas is not (1 or 2) ||
            discount.NuolaidosDydis is not (>= 1m and <= 90m))
            return BadRequest(new
            {
                message = "Neteisingi nuolaidos kodo nustatymai."
            });

        var maxUses = discount.MaksimalusPanaudojimųSkaičius ??
            (discount.Tipas == 1 ? 1 : (int?)null);
        if (maxUses.HasValue &&
            await db.Set<Mokėjimas>().CountAsync(
                payment =>
                    payment.FkNuolaidosKodasidNuolaidosKodas ==
                    discount.IdNuolaidosKodas,
                cancellationToken) >= maxUses.Value)
            return Conflict(new
            {
                message = "Nuolaidos kodas jau panaudotas maksimalų kartų skaičių."
            });

        var percentage = discount.NuolaidosDydis.Value;

        var savings = Math.Round(
            reservation.BendraKaina * percentage / 100m,
            2,
            MidpointRounding.AwayFromZero
        );

        return Ok(new
        {
            code = discount.Kodas,
            percentage,
            originalTotal = reservation.BendraKaina,
            discountAmount = savings,
            finalTotal = reservation.BendraKaina - savings
        });
    }
}