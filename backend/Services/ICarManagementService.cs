using Microsoft.AspNetCore.Http;
using RiedaLT.Api.DTOs;

namespace RiedaLT.Api.Services;

public interface ICarManagementService
{
    Task<IReadOnlyList<CarManagementResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<CarManagementResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<CarManagementResponse> CreateAsync(
        CreateCarRequest request,
        CancellationToken cancellationToken);

    Task<CarManagementResponse?> UpdateAsync(
        int id,
        UpdateCarRequest request,
        CancellationToken cancellationToken);

    Task<CarManagementResponse?> UploadPhotoAsync(
        int id,
        IFormFile photo,
        CancellationToken cancellationToken);

    Task<CarDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}

public enum CarDeleteResult
{
    Deleted,
    NotFound,
    HasReservations
}
