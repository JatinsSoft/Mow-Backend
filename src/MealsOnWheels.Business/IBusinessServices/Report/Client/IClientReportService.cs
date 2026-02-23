
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.Report.Client
{
    public interface IClientReportService
    {
        Task<ServiceOperationResult<byte[]?>> GetClientsCsvByKitchenIdAsync(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<byte[]?>> GetDriverlistAssociationCsvByKitchenIdAsync(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<byte[]?>> GetExceptionsCsvByKitchenIdAsync(RequestIdDto request, CancellationToken ct);

    }
}
