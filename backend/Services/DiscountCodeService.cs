using System.Globalization;
using System.Data;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

public sealed class DiscountCodeService(RiedaLtContext db)
    : IDiscountCodeService
{
    private const string CodeAlphabet =
        "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public async Task<IReadOnlyList<DiscountCodeResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var discounts = await db.Set<NuolaidosKodas>()
            .AsNoTracking()
            .Include(discount => discount.TipasNavigation)
            .OrderByDescending(discount => discount.IdNuolaidosKodas)
            .Select(discount => new
            {
                Discount = discount,
                Uses = discount.Mokėjimas.Count
            })
            .ToListAsync(cancellationToken);

        return discounts
            .Select(item => Map(item.Discount, item.Uses))
            .ToList();
    }

    public async Task<DiscountCodeResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var discount = await db.Set<NuolaidosKodas>()
            .AsNoTracking()
            .Include(item => item.TipasNavigation)
            .FirstOrDefaultAsync(
                item => item.IdNuolaidosKodas == id,
                cancellationToken);

        if (discount is null)
            return null;

        var uses = await db.Set<Mokėjimas>()
            .CountAsync(
                payment =>
                    payment.FkNuolaidosKodasidNuolaidosKodas == id,
                cancellationToken);

        return Map(discount, uses);
    }

    public async Task<DiscountCodeResponse> CreateAsync(
        int employeeId,
        CreateDiscountCodeRequest request,
        CancellationToken cancellationToken)
    {
        if (request.ValidFrom == default || request.ValidUntil == default)
        {
            throw new ArgumentException(
                "Įveskite nuolaidos kodo galiojimo datas.");
        }

        if (decimal.Truncate(request.Amount) != request.Amount)
        {
            throw new ArgumentException(
                "Nuolaidos procentas turi būti sveikasis skaičius.");
        }

        if (request.MaxUses is < 1 or > 100000)
        {
            throw new ArgumentException(
                "Panaudojimų skaičius turi būti nuo 1 iki 100000.");
        }

        if (request.ValidUntil.Date < request.ValidFrom.Date)
        {
            throw new ArgumentException(
                "Galiojimo pabaiga negali būti ankstesnė už pradžią.");
        }

        var employeeExists = await db.Set<Darbuotojas>()
            .AnyAsync(
                employee => employee.IdDarbuotojas == employeeId,
                cancellationToken);

        if (!employeeExists)
        {
            throw new InvalidOperationException(
                "Prisijungęs administratorius nerastas darbuotojų sąraše.");
        }

        var typeName = request.MaxUses == 1
            ? "Vienkartinis"
            : "Daugkartinis";
        var type = await db.Set<NuolaidosKodoTipas>()
            .FirstOrDefaultAsync(
                item => item.Name == typeName,
                cancellationToken);

        if (type is null)
        {
            throw new ArgumentException(
                "Pasirinkite galiojantį nuolaidos kodo tipą.");
        }

        string code = "";
        var uniqueCodeFound = false;

        for (var attempt = 0; attempt < 5; attempt++)
        {
            code = GenerateCode(request.Amount);
            if (!await db.Set<NuolaidosKodas>().AnyAsync(
                    item => item.Kodas == code,
                    cancellationToken))
            {
                uniqueCodeFound = true;
                break;
            }
        }

        if (!uniqueCodeFound)
        {
            throw new InvalidOperationException(
                "Nepavyko sugeneruoti unikalaus kodo. Bandykite dar kartą.");
        }

        var discount = new NuolaidosKodas
        {
            Kodas = code,
            GaliojimoPradžia = request.ValidFrom.Date,
            GaliojimoPabaiga = request.ValidUntil.Date,
            Aktyvus = true,
            Tipas = type.IdNuolaidosKodoTipas,
            FkDarbuotojasidDarbuotojas = employeeId,
            TipasNavigation = type,
            NuolaidosDydis = request.Amount,
            MaksimalusPanaudojimųSkaičius = request.MaxUses
        };

        db.Set<NuolaidosKodas>().Add(discount);
        await db.SaveChangesAsync(cancellationToken);

        return Map(discount, 0);
    }

    public async Task<bool> DeactivateAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var discount = await db.Set<NuolaidosKodas>()
            .FirstOrDefaultAsync(
                item => item.IdNuolaidosKodas == id,
                cancellationToken);

        if (discount is null)
            return false;

        discount.Aktyvus = false;
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<DiscountCodeDeleteResult> DeletePermanentlyAsync(
        int id,
        CancellationToken cancellationToken)
    {
        await using var transaction =
            await db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable,
                cancellationToken);

        var discount = await db.Set<NuolaidosKodas>()
            .FirstOrDefaultAsync(
                item => item.IdNuolaidosKodas == id,
                cancellationToken);

        if (discount is null)
            return DiscountCodeDeleteResult.NotFound;

        var hasPayments = await db.Set<Mokėjimas>()
            .AnyAsync(
                payment =>
                    payment.FkNuolaidosKodasidNuolaidosKodas == id,
                cancellationToken);

        if (hasPayments)
            return DiscountCodeDeleteResult.HasPayments;

        db.Set<NuolaidosKodas>().Remove(discount);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return DiscountCodeDeleteResult.Deleted;
    }

    private static string GenerateCode(decimal amount)
    {
        var prefix = amount switch
        {
            <= 10m => "MA",
            <= 25m => "NU",
            <= 50m => "DID",
            _ => "VIP"
        };
        var amountText = amount.ToString("0", CultureInfo.InvariantCulture);
        var randomBytes = RandomNumberGenerator.GetBytes(8);
        var randomPart = new string(
            randomBytes
                .Select(value => CodeAlphabet[value % CodeAlphabet.Length])
                .ToArray());
        var codeBody = $"{prefix}{amountText}{randomPart}";
        var checksum = codeBody
            .Select((character, index) =>
                character * (index + 1))
            .Sum();
        var checkCharacter = CodeAlphabet[checksum % CodeAlphabet.Length];

        return $"RLT-{prefix}{amountText}-{randomPart}-{checkCharacter}";
    }

    private static DiscountCodeResponse Map(
        NuolaidosKodas discount,
        int uses) =>
        new(
            discount.IdNuolaidosKodas,
            discount.Kodas,
            discount.NuolaidosDydis ?? 0m,
            new DateTimeOffset(
                DateTime.SpecifyKind(
                    discount.GaliojimoPradžia.Date,
                    DateTimeKind.Utc)),
            new DateTimeOffset(
                DateTime.SpecifyKind(
                    discount.GaliojimoPabaiga.Date,
                    DateTimeKind.Utc)),
            discount.TipasNavigation.Name,
            discount.MaksimalusPanaudojimųSkaičius ??
                (discount.Tipas == 1 ? 1 : null),
            discount.Aktyvus,
            uses
        );
}
