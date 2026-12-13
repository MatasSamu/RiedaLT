using Microsoft.EntityFrameworkCore;
using RiedaLT.Api.Data;
using RiedaLT.Api.DTOs;
using RiedaLT.Api.Models;

namespace RiedaLT.Api.Services;

public sealed class AdminUsersService(RiedaLtContext db)
    : IAdminUsersService
{
    public async Task<IReadOnlyList<AdminUserResponse>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var customers = await db.Set<Klientas>()
            .AsNoTracking()
            .Where(customer =>
                !customer.ElPaštas.EndsWith(AccountService.DeletedEmailDomain))
            .Select(customer => new AdminUserResponse(
                customer.IdKlientas,
                customer.Vardas,
                customer.Pavardė,
                customer.ElPaštas,
                "customer",
                "customer"))
            .ToListAsync(cancellationToken);

        var employees = await db.Set<Darbuotojas>()
            .AsNoTracking()
            .Where(employee =>
                !employee.Elpaštas.EndsWith(AccountService.DeletedEmailDomain))
            .Select(employee => new AdminUserResponse(
                employee.IdDarbuotojas,
                employee.Vardas,
                employee.Pavardė,
                employee.Elpaštas,
                "employee",
                employee.PareigosNavigation.Name.ToLower() ==
                    "administratorius"
                        ? "admin"
                        : "employee"))
            .ToListAsync(cancellationToken);

        return customers
            .Concat(employees)
            .OrderBy(user => user.FirstName)
            .ThenBy(user => user.LastName)
            .ThenBy(user => user.Email)
            .ToList();
    }

    public async Task<AdminUserRoleUpdateResult> UpdateEmployeeRoleAsync(
        int employeeId,
        string role,
        int currentAdminId,
        CancellationToken cancellationToken)
    {
        if (employeeId == currentAdminId)
            return AdminUserRoleUpdateResult.CannotChangeOwnRole;

        var roleName = role.Trim().ToLowerInvariant() switch
        {
            "admin" => "administratorius",
            "employee" => "vairuotojas",
            _ => null
        };

        if (roleName is null)
            return AdminUserRoleUpdateResult.InvalidRole;

        var employee = await db.Set<Darbuotojas>()
            .FirstOrDefaultAsync(
                item => item.IdDarbuotojas == employeeId,
                cancellationToken);

        if (employee is null)
            return AdminUserRoleUpdateResult.NotFound;

        var position = await db.Set<DarbuotojųPareigos>()
            .FirstOrDefaultAsync(
                item => item.Name.ToLower() == roleName,
                cancellationToken);

        if (position is null)
            return AdminUserRoleUpdateResult.RoleNotFound;

        employee.Pareigos = position.IdDarbuotojųPareigos;
        employee.PareigosNavigation = position;

        await db.SaveChangesAsync(cancellationToken);
        return AdminUserRoleUpdateResult.Updated;
    }
}
