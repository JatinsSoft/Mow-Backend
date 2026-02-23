using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.ReportData.DriverList;
using MealsOnWheels.Shared.DTO.ReportData.LabelList;
using MealsOnWheels.Shared.DTO.ReportData.TrayList;
using MealsOnWheels.Shared.DTO.Request;


namespace MealsOnWheels.Data.IRepository.Report
{
    public interface IReportRepository : IMowRepository<MowKitchen>
    {
        Task<List<TrayListDto>> GetTrayListAsync(TrayListRequest listRequest, CancellationToken ct);
        Task<List<DriverOrderDto>> GetDriverListAsync(CustomListRequest listRequest, CancellationToken ct);
        Task<List<LabelListDto>> GetLabelListAsync(CustomListRequest listRequest, CancellationToken ct,RequestIdDto id);
        Task<List<RouteSummaryDto>> GetRouteMealAsync(List<DriverOrderDto> driverOrders, CancellationToken ct);

    }

}
