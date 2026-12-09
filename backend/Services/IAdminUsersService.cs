using RiedaLT.Api.DTOs;

namespace RiedaLT.Api.Services;

public interface IAdminUsersService
{
    Task<IReadOnlyList<AdminUserResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<AdminUserRoleUpdateResult> UpdateEmployeeRoleAsync(
        int employeeId,
        string role,
        int currentAdminId,
        CancellationToken cancellationToken);
}

public enum AdminUserRoleUpdateResult
{
    Updated,
    NotFound,
    CannotChangeOwnRole,
    InvalidRole,
    RoleNotFound
}
