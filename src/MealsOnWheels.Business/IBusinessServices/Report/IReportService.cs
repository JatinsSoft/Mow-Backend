using MealsOnWheels.Shared.DTO.ReportData.TrayList;
using MealsOnWheels.Shared.OperationResult;

namespace MealsOnWheels.Business.IBusinessServices.Report
{
    public interface IReportService
    {
        Task<ServiceOperationResult<List<byte[]?>>> TrayList(TrayListRequest listRequest, CancellationToken ct);
        Task<ServiceOperationResult<byte[]?>> DriverList(CustomListRequest listRequest, CancellationToken ct);
        Task<ServiceOperationResult<byte[]?>> LabelList(CustomListRequest listRequest, CancellationToken ct);

    }
}
