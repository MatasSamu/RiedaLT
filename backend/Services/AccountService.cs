using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

public enum AccountUpdateStatus
{
    Updated,
    NotFound,
    EmailTaken
}

public sealed record AccountUpdateResult(
    AccountUpdateStatus Status,
    AccountResponse? Account
);

public enum AccountDeleteResult
{
    Deleted,
    NotFound
}

/// <summary>
/// AKD control class "Paskyros valdiklis": reads, edits and removes
/// customer (Klientas) and employee (Darbuotojas) accounts.
/// </summary>
public sealed partial class AccountService(RiedaLtContext db)
{
    public const string CustomerType = "customer";
    public const string EmployeeType = "employee";

    /// <summary>
    /// Accounts that still have history (reservations, payments, reports...)
    /// cannot be removed from the database because of foreign keys. Their
    /// personal data is wiped and the e-mail is replaced with an address in
    /// this domain, so the account can no longer be used.
    /// </summary>
    public const string DeletedEmailDomain = "@riedalt.invalid";

    private const string AdminPositionName = "administratorius";
    private const string EmployeePositionName = "vairuotojas";

    public static bool IsDeletedEmail(string email) =>
        email.EndsWith(DeletedEmailDomain, StringComparison.OrdinalIgnoreCase);

    public static string UserTypeFromRole(string? role) =>
        role == "customer" ? CustomerType : EmployeeType;

    // 2–3: Paprašyti paskyros duomenų / Grąžinti paskyros duomenis
    public async Task<AccountResponse?> GetAccountAsync(
        string userType,
        int id,
        bool isCurrentUser,
        CancellationToken cancellationToken)
    {
        if (userType == CustomerType)
        {
            var customer = await db.Set<Klientas>()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    item => item.IdKlientas == id,
                    cancellationToken);

            return customer is null || IsDeletedEmail(customer.ElPaštas)
                ? null
                : ToResponse(customer, isCurrentUser);
        }

        if (userType != EmployeeType)
            return null;

        var employee = await db.Set<Darbuotojas>()
            .AsNoTracking()
            .Include(item => item.PareigosNavigation)
            .FirstOrDefaultAsync(
                item => item.IdDarbuotojas == id,
                cancellationToken);

        return employee is null || IsDeletedEmail(employee.Elpaštas)
            ? null
            : ToResponse(employee, isCurrentUser);
    }

    // 6: Tikrinti pakeistų duomenų formatą
    public static IReadOnlyList<string> ValidateFormat(
        UpdateAccountRequest request,
        string userType)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.FirstName) ||
            request.FirstName.Trim().Length > 255)
        {
            errors.Add("Vardas privalomas ir negali viršyti 255 simbolių.");
        }

        if (string.IsNullOrWhiteSpace(request.LastName) ||
            request.LastName.Trim().Length > 255)
        {
            errors.Add("Pavardė privaloma ir negali viršyti 255 simbolių.");
        }

        if (string.IsNullOrWhiteSpace(request.Email) ||
            request.Email.Trim().Length > 255 ||
            !new EmailAddressAttribute().IsValid(request.Email.Trim()) ||
            IsDeletedEmail(request.Email.Trim()))
        {
            errors.Add("Įveskite teisingą el. pašto adresą.");
        }

        if (string.IsNullOrWhiteSpace(request.Phone) ||
            !PhonePattern().IsMatch(request.Phone.Trim()))
        {
            errors.Add(
                "Telefono numeris turi būti 7–20 simbolių ir sudarytas iš skaitmenų (galima +, tarpai, skliaustai, brūkšneliai).");
        }

        if (userType == CustomerType &&
            (request.BirthDate is null ||
             request.BirthDate >= DateOnly.FromDateTime(DateTime.Today) ||
             request.BirthDate < new DateOnly(1900, 1, 1)))
        {
            errors.Add("Įveskite galiojančią gimimo datą.");
        }

        if (!string.IsNullOrEmpty(request.NewPassword) &&
            (request.NewPassword.Length < 8 || request.NewPassword.Length > 128))
        {
            errors.Add("Naują slaptažodį turi sudaryti 8–128 simboliai.");
        }

        return errors;
    }

    // 7–8: Išsaugoti pakeistus paskyros duomenis / Patvirtinti atnaujinimą
    public async Task<AccountUpdateResult> UpdateAsync(
        string userType,
        int id,
        UpdateAccountRequest request,
        bool isCurrentUser,
        CancellationToken cancellationToken)
    {
        var email = request.Email!.Trim().ToLowerInvariant();

        if (await EmailTakenAsync(email, userType, id, cancellationToken))
            return new AccountUpdateResult(AccountUpdateStatus.EmailTaken, null);

        if (userType == CustomerType)
        {
            var customer = await db.Set<Klientas>()
                .FirstOrDefaultAsync(
                    item => item.IdKlientas == id,
                    cancellationToken);

            if (customer is null || IsDeletedEmail(customer.ElPaštas))
                return new AccountUpdateResult(AccountUpdateStatus.NotFound, null);

            customer.Vardas = request.FirstName!.Trim();
            customer.Pavardė = request.LastName!.Trim();
            customer.ElPaštas = email;
            customer.Telefonas = request.Phone!.Trim();
            customer.GimimoData =
                request.BirthDate!.Value.ToDateTime(TimeOnly.MinValue);

            if (!string.IsNullOrEmpty(request.NewPassword))
            {
                customer.SlaptažodžioMaiša = new PasswordHasher<Klientas>()
                    .HashPassword(customer, request.NewPassword);
            }

            await db.SaveChangesAsync(cancellationToken);

            return new AccountUpdateResult(
                AccountUpdateStatus.Updated,
                ToResponse(customer, isCurrentUser));
        }

        var employee = await db.Set<Darbuotojas>()
            .Include(item => item.PareigosNavigation)
            .FirstOrDefaultAsync(
                item => item.IdDarbuotojas == id,
                cancellationToken);

        if (employee is null || IsDeletedEmail(employee.Elpaštas))
            return new AccountUpdateResult(AccountUpdateStatus.NotFound, null);

        employee.Vardas = request.FirstName!.Trim();
        employee.Pavardė = request.LastName!.Trim();
        employee.Elpaštas = email;
        employee.Telefonas = request.Phone!.Trim();

        if (!string.IsNullOrEmpty(request.NewPassword))
        {
            employee.SlaptažodžioMaiša = new PasswordHasher<Darbuotojas>()
                .HashPassword(employee, request.NewPassword);
        }

        await db.SaveChangesAsync(cancellationToken);

        return new AccountUpdateResult(
            AccountUpdateStatus.Updated,
            ToResponse(employee, isCurrentUser));
    }

    // 6–7: Pašalinti naudotojo paskyrą / Patvirtinti paskyros pašalinimą
    public async Task<AccountDeleteResult> DeleteAsync(
        string userType,
        int id,
        CancellationToken cancellationToken)
    {
        return userType == CustomerType
            ? await DeleteCustomerAsync(id, cancellationToken)
            : userType == EmployeeType
                ? await DeleteEmployeeAsync(id, cancellationToken)
                : AccountDeleteResult.NotFound;
    }

    private async Task<AccountDeleteResult> DeleteCustomerAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var customer = await db.Set<Klientas>()
            .Include(item => item.Atsiliepimas)
            .FirstOrDefaultAsync(
                item => item.IdKlientas == id,
                cancellationToken);

        if (customer is null || IsDeletedEmail(customer.ElPaštas))
            return AccountDeleteResult.NotFound;

        db.Set<Atsiliepimas>().RemoveRange(customer.Atsiliepimas);

        var hasReservations = await db.Set<Rezervacija>()
            .AnyAsync(
                item => item.FkKlientasidKlientas == id,
                cancellationToken);

        if (hasReservations)
        {
            // Reservations and payments must stay for financial reports.
            customer.Vardas = "Pašalinta";
            customer.Pavardė = "paskyra";
            customer.ElPaštas = $"klientas.{id}{DeletedEmailDomain}";
            customer.Telefonas = "-";
            customer.SlaptažodžioMaiša = null;
        }
        else
        {
            db.Set<Klientas>().Remove(customer);
        }

        await db.SaveChangesAsync(cancellationToken);
        return AccountDeleteResult.Deleted;
    }

    private async Task<AccountDeleteResult> DeleteEmployeeAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var employee = await db.Set<Darbuotojas>()
            .Include(item => item.PareigosNavigation)
            .Include(item => item.FkAutomobilisidAutomobilis)
            .FirstOrDefaultAsync(
                item => item.IdDarbuotojas == id,
                cancellationToken);

        if (employee is null || IsDeletedEmail(employee.Elpaštas))
            return AccountDeleteResult.NotFound;

        employee.FkAutomobilisidAutomobilis.Clear();

        var hasHistory =
            await db.Set<Rezervacija>().AnyAsync(
                item => item.FkDarbuotojasidDarbuotojas == id, cancellationToken) ||
            await db.Set<Ataskaita>().AnyAsync(
                item => item.FkDarbuotojasidDarbuotojas == id, cancellationToken) ||
            await db.Set<Naujienlaiškis>().AnyAsync(
                item => item.FkDarbuotojasidDarbuotojas == id, cancellationToken) ||
            await db.Set<NuolaidosKodas>().AnyAsync(
                item => item.FkDarbuotojasidDarbuotojas == id, cancellationToken);

        if (hasHistory)
        {
            employee.Vardas = "Pašalinta";
            employee.Pavardė = "paskyra";
            employee.Elpaštas = $"darbuotojas.{id}{DeletedEmailDomain}";
            employee.Telefonas = "-";
            employee.SlaptažodžioMaiša = null;

            var employeePosition = await db.Set<DarbuotojųPareigos>()
                .FirstOrDefaultAsync(
                    item => item.Name.ToLower() == EmployeePositionName,
                    cancellationToken);

            if (employeePosition is not null)
            {
                employee.Pareigos = employeePosition.IdDarbuotojųPareigos;
                employee.PareigosNavigation = employeePosition;
            }
        }
        else
        {
            db.Set<Darbuotojas>().Remove(employee);
        }

        await db.SaveChangesAsync(cancellationToken);
        return AccountDeleteResult.Deleted;
    }

    private async Task<bool> EmailTakenAsync(
        string email,
        string userType,
        int id,
        CancellationToken cancellationToken)
    {
        var customerTaken = await db.Set<Klientas>()
            .AnyAsync(
                item =>
                    item.ElPaštas.ToLower() == email &&
                    !(userType == CustomerType && item.IdKlientas == id),
                cancellationToken);

        if (customerTaken)
            return true;

        return await db.Set<Darbuotojas>()
            .AnyAsync(
                item =>
                    item.Elpaštas.ToLower() == email &&
                    !(userType == EmployeeType && item.IdDarbuotojas == id),
                cancellationToken);
    }

    private static AccountResponse ToResponse(
        Klientas customer,
        bool isCurrentUser) =>
        new(
            customer.IdKlientas,
            CustomerType,
            "customer",
            customer.Vardas,
            customer.Pavardė,
            customer.ElPaštas,
            customer.Telefonas,
            DateOnly.FromDateTime(customer.GimimoData),
            isCurrentUser);

    private static AccountResponse ToResponse(
        Darbuotojas employee,
        bool isCurrentUser) =>
        new(
            employee.IdDarbuotojas,
            EmployeeType,
            employee.PareigosNavigation.Name.Equals(
                AdminPositionName,
                StringComparison.OrdinalIgnoreCase)
                ? "admin"
                : "employee",
            employee.Vardas,
            employee.Pavardė,
            employee.Elpaštas,
            employee.Telefonas,
            null,
            isCurrentUser);

    [GeneratedRegex(@"^(?=.{7,20}$)\+?[0-9 ()\-]+$")]
    private static partial Regex PhonePattern();
}
