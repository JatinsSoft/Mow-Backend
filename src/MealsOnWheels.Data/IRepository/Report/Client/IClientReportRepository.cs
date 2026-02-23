using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Data.IRepository.Report.Client
{
    public interface IClientReportRepository
    {
          Task<List<ClientReportDto>> GetClientsByKitchenIdAsync(RequestIdDto kitchenId, CancellationToken ct);
          Task<List<ClientReportDto>> GetDriverlistAssociationByKitchenIdAsync(RequestIdDto kitchenId, CancellationToken ct);
          Task<List<ExceptionReportDto>> GetExceptionListingByKitchenIdAsync(RequestIdDto request, CancellationToken ct);

    }
}
