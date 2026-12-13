using RiedaLT.Api.DTOs;

namespace RiedaLT.Api.Services;

public interface IDiscountCodeService
{
    Task<IReadOnlyList<DiscountCodeResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<DiscountCodeResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<DiscountCodeResponse> CreateAsync(
        int employeeId,
        CreateDiscountCodeRequest request,
        CancellationToken cancellationToken);
}
