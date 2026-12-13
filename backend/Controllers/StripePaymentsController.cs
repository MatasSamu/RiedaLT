using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.Models;
using Stripe;
using Stripe.Checkout;

namespace RiedaLT.Api.Controllers;

[ApiController]
[Authorize(Roles = "customer")]
[Route("api/payments/stripe")]
public class StripePaymentsController(
    RiedaLtContext db,
    IConfiguration configuration
) : ControllerBase
{
    public record CheckoutRequest(
        int ReservationId,
        string? DiscountCode,
        decimal ExpectedTotal
    );

    public record ConfirmRequest(
        int ReservationId,
        string? SessionId
    );

    private int ClientId =>
        int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier
            )!
        );

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout(
        CheckoutRequest request
    )
    {
        var secretKey = configuration["Stripe:SecretKey"];

        if (string.IsNullOrWhiteSpace(secretKey) ||
            !secretKey.StartsWith("sk_test_"))
        {
            return BadRequest(new
            {
                message = "Stripe testinė aplinka nesukonfigūruota."
            });
        }

        var reservation = await db.Set<Rezervacija>()
            .AsNoTracking()
            .FirstOrDefaultAsync(r =>
                r.IdRezervacija == request.ReservationId &&
                r.FkKlientasidKlientas == ClientId
            );

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervacija nerasta."
            });
        }

        if (reservation.Būsena != 5 ||
            reservation.Pradžia < DateTime.Today)
        {
            return Conflict(new
            {
                message = "Rezervacijos apmokėti negalima."
            });
        }

        if (await db.Set<Mokėjimas>().AnyAsync(p =>
            p.FkRezervacijaidRezervacija ==
            reservation.IdRezervacija))
        {
            return Conflict(new
            {
                message = "Rezervacija jau apmokėta."
            });
        }

        decimal total = reservation.BendraKaina;
        int? discountId = null;
        string discountCode = "";

        if (!string.IsNullOrWhiteSpace(request.DiscountCode))
        {
            var code = request.DiscountCode
                .Trim()
                .ToUpperInvariant();

            var matches = await db.Set<NuolaidosKodas>()
                .AsNoTracking()
                .Where(d => d.Kodas == code)
                .Take(2)
                .ToListAsync();

            if (matches.Count != 1)
            {
                return BadRequest(new
                {
                    message = "Nuolaidos kodas nerastas."
                });
            }

            var discount = matches[0];

            if (!discount.Aktyvus ||
                DateTime.Today <
                    discount.GaliojimoPradžia.Date ||
                DateTime.Today >
                    discount.GaliojimoPabaiga.Date)
            {
                return BadRequest(new
                {
                    message = "Nuolaidos kodas negalioja."
                });
            }

            if (discount.Tipas is not (1 or 2) ||
                discount.NuolaidosDydis
                    is not (>= 1m and <= 90m))
            {
                return BadRequest(new
                {
                    message = "Neteisingi nuolaidos nustatymai."
                });
            }

            var maxUses = discount.MaksimalusPanaudojimųSkaičius ??
                (discount.Tipas == 1 ? 1 : (int?)null);
            if (maxUses.HasValue &&
                await db.Set<Mokėjimas>().CountAsync(p =>
                    p.FkNuolaidosKodasidNuolaidosKodas ==
                    discount.IdNuolaidosKodas) >= maxUses.Value)
            {
                return Conflict(new
                {
                    message = "Nuolaidos kodas jau panaudotas maksimalų kartų skaičių."
                });
            }

            var savings = Math.Round(
                total * discount.NuolaidosDydis.Value / 100m,
                2,
                MidpointRounding.AwayFromZero
            );

            total -= savings;

            discountId = discount.IdNuolaidosKodas;
            discountCode = discount.Kodas;
        }

        if (total != request.ExpectedTotal)
        {
            return Conflict(new
            {
                message = "Mokėtina suma pasikeitė. Atnaujinkite kainą."
            });
        }

        if (total < 0.50m)
        {
            return BadRequest(new
            {
                message = "Mokėjimo suma per maža."
            });
        }

        long amount = (long)Math.Round(
            total * 100m,
            0,
            MidpointRounding.AwayFromZero
        );

        var client = new StripeClient(secretKey);
        var service = new SessionService(client);

        try
        {
            await foreach (var existing in
                service.ListAutoPagingAsync(
                    new SessionListOptions
                    {
                        Limit = 100
                    }))
            {
                if (existing.Metadata == null ||
                    existing.Metadata.GetValueOrDefault(
                        "application"
                    ) != "RiedaLT" ||
                    existing.Metadata.GetValueOrDefault(
                        "reservation_number"
                    ) != reservation.RezervacijosNr ||
                    existing.Metadata.GetValueOrDefault(
                        "reservation_id"
                    ) != reservation.IdRezervacija.ToString() ||
                    existing.Metadata.GetValueOrDefault(
                        "client_id"
                    ) != ClientId.ToString())
                {
                    continue;
                }

                if (existing.PaymentStatus == "paid")
                {
                    return Conflict(new
                    {
                        message = "Stripe mokėjimas jau atliktas. Paspauskite mokėjimo patikrinimo mygtuką."
                    });
                }

                if (existing.Status == "open")
                {
                    if (existing.AmountTotal == amount &&
                        existing.Metadata.GetValueOrDefault(
                            "discount_code"
                        ) == discountCode)
                    {
                        return Ok(new
                        {
                            url = existing.Url,
                            sessionId = existing.Id
                        });
                    }

                    await service.ExpireAsync(existing.Id);
                }
            }

            var options = new SessionCreateOptions
            {
                Mode = "payment",

                SuccessUrl =
                    "http://localhost:5173/payment" +
                    $"?reservationId={reservation.IdRezervacija}" +
                    "&session_id={CHECKOUT_SESSION_ID}",

                CancelUrl =
                    "http://localhost:5173/payment" +
                    $"?reservationId={reservation.IdRezervacija}" +
                    "&cancelled=true",

                ClientReferenceId =
                    reservation.RezervacijosNr,

                Metadata = new Dictionary<string, string>
                {
                    ["application"] = "RiedaLT",

                    ["reservation_id"] =
                        reservation.IdRezervacija.ToString(),

                    ["reservation_number"] =
                        reservation.RezervacijosNr,

                    ["client_id"] = ClientId.ToString(),

                    ["discount_id"] =
                        discountId?.ToString() ?? "",

                    ["discount_code"] = discountCode
                },

                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        Quantity = 1,

                        PriceData =
                            new SessionLineItemPriceDataOptions
                            {
                                Currency = "eur",

                                UnitAmount = amount,

                                ProductData =
                                    new SessionLineItemPriceDataProductDataOptions
                                    {
                                        Name =
                                            "RiedaLT automobilio nuoma",

                                        Description =
                                            reservation.RezervacijosNr
                                    }
                            }
                    }
                }
            };

            var session = await service.CreateAsync(options);

            return Ok(new
            {
                url = session.Url,
                sessionId = session.Id
            });
        }
        catch (StripeException)
        {
            return BadRequest(new
            {
                message = "Nepavyko sukurti Stripe mokėjimo sesijos."
            });
        }
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> Confirm(
        ConfirmRequest request
    )
    {
        var secretKey = configuration["Stripe:SecretKey"];

        if (string.IsNullOrWhiteSpace(secretKey) ||
            !secretKey.StartsWith("sk_test_"))
        {
            return BadRequest(new
            {
                message = "Stripe nesukonfigūruotas."
            });
        }

        var client = new StripeClient(secretKey);
        var service = new SessionService(client);

        await using var tx =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable
            );

        var reservation = await db.Set<Rezervacija>()
            .FirstOrDefaultAsync(r =>
                r.IdRezervacija == request.ReservationId &&
                r.FkKlientasidKlientas == ClientId
            );

        if (reservation is null)
        {
            return NotFound(new
            {
                message = "Rezervacija nerasta."
            });
        }

        var existingPayment = await db.Set<Mokėjimas>()
            .FirstOrDefaultAsync(p =>
                p.FkRezervacijaidRezervacija ==
                reservation.IdRezervacija
            );

        if (existingPayment != null &&
            reservation.Būsena == 1)
        {
            return Ok(new
            {
                message = "Rezervacija jau apmokėta.",
                amount = existingPayment.Suma
            });
        }

        if (reservation.Būsena != 5 ||
            existingPayment != null)
        {
            return Conflict(new
            {
                message = "Rezervacijos apmokėti negalima."
            });
        }

        Session? session = null;

        bool MatchesReservation(Session candidate)
        {
            return candidate.Metadata != null &&
                candidate.Metadata.GetValueOrDefault(
                    "application"
                ) == "RiedaLT" &&
                candidate.Metadata.GetValueOrDefault(
                    "reservation_id"
                ) == reservation.IdRezervacija.ToString() &&
                candidate.Metadata.GetValueOrDefault(
                    "reservation_number"
                ) == reservation.RezervacijosNr &&
                candidate.Metadata.GetValueOrDefault(
                    "client_id"
                ) == ClientId.ToString();
        }

        try
        {
            if (!string.IsNullOrWhiteSpace(request.SessionId))
            {
                session = await service.GetAsync(
                    request.SessionId
                );
            }
            else
            {
                await foreach (var candidate in
                    service.ListAutoPagingAsync(
                        new SessionListOptions
                        {
                            Limit = 100
                        }))
                {
                    if (MatchesReservation(candidate) &&
                        candidate.PaymentStatus == "paid" &&
                        candidate.Status == "complete")
                    {
                        session = candidate;
                        break;
                    }
                }
            }
        }
        catch (StripeException)
        {
            return BadRequest(new
            {
                message = "Nepavyko patikrinti Stripe mokėjimo."
            });
        }

        if (session is null ||
            !MatchesReservation(session))
        {
            return NotFound(new
            {
                message = "Stripe mokėjimas nerastas."
            });
        }

        if (session.PaymentStatus != "paid" ||
            session.Status != "complete" ||
            session.Mode != "payment" ||
            session.Livemode ||
            session.Currency != "eur" ||
            session.AmountTotal is null)
        {
            return Conflict(new
            {
                message = "Stripe mokėjimas dar nepatvirtintas."
            });
        }

        decimal expectedTotal = reservation.BendraKaina;
        int? discountId = null;

        var discountIdText =
            session.Metadata.GetValueOrDefault(
                "discount_id"
            );

        if (!string.IsNullOrWhiteSpace(discountIdText))
        {
            if (!int.TryParse(discountIdText, out int parsedId))
            {
                return BadRequest(new
                {
                    message = "Neteisingi nuolaidos duomenys."
                });
            }

            var discount = await db.Set<NuolaidosKodas>()
                .FirstOrDefaultAsync(d =>
                    d.IdNuolaidosKodas == parsedId
                );

            if (discount is null ||
                discount.Tipas is not (1 or 2) ||
                discount.NuolaidosDydis
                    is not (>= 1m and <= 90m) ||
                discount.Kodas !=
                    session.Metadata.GetValueOrDefault(
                        "discount_code"
                    ))
            {
                return Conflict(new
                {
                    message = "Nuolaidos duomenys pasikeitė."
                });
            }

            var maxUses = discount.MaksimalusPanaudojimųSkaičius ??
                (discount.Tipas == 1 ? 1 : (int?)null);
            if (maxUses.HasValue &&
                await db.Set<Mokėjimas>().CountAsync(p =>
                    p.FkNuolaidosKodasidNuolaidosKodas ==
                    parsedId) >= maxUses.Value)
            {
                return Conflict(new
                {
                    message = "Nuolaidos kodas jau panaudotas maksimalų kartų skaičių."
                });
            }

            var savings = Math.Round(
                expectedTotal *
                discount.NuolaidosDydis.Value / 100m,
                2,
                MidpointRounding.AwayFromZero
            );

            expectedTotal -= savings;
            discountId = parsedId;
        }

        decimal paidAmount =
            session.AmountTotal.Value / 100m;

        if (paidAmount != expectedTotal)
        {
            return Conflict(new
            {
                message = "Stripe ir rezervacijos sumos nesutampa."
            });
        }

        var payment = new Mokėjimas
        {
            MokėjimoNr = reservation.IdRezervacija,
            Suma = paidAmount,
            Data = DateTime.Today,
            MokėjimoBūdas = 4,

            FkRezervacijaidRezervacija =
                reservation.IdRezervacija,

            FkNuolaidosKodasidNuolaidosKodas =
                discountId
        };

        db.Add(payment);

        reservation.BendraKaina = paidAmount;
        reservation.Būsena = 1;

        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Mokėjimo išsaugoti nepavyko. Pakartokite patvirtinimą."
            });
        }

        return Ok(new
        {
            message = "Mokėjimas sėkmingai patvirtintas.",
            amount = paidAmount
        });
    }
}