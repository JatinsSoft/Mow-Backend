using MealsOnWheels.Shared.DTO.ReportData.DriverList;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.ReportData.DriverList
{
    public class DriverAndRouteSummaryDto
    {
        public List<DriverOrderDto> DriverOrders { get; set; }
        public List<RouteSummaryDto> RouteSummaries { get; set; }
    }
}


