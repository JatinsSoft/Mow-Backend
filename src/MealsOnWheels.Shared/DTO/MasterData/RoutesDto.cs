using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.MasterData
{

    public class RoutesDto
    {
        public long Id { get; set; }

        public long? RouteId { get; set; }
        public long DriverAssciationId { get; set; }
        public long KitchenId { get; set; }

        public string? RouteName { get; set; }

        public string? Status { get; set; }

        public long SystemOwner { get; set; }

    }

    public class RoutesResponseDto
    {
        public long Id { get; set; }

        public long? RouteId { get; set; }

        public string? RouteName { get; set; }

        public long DriverAssciationId { get; set; }
        public long kitchenId { get; set; }

        public string? Status { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? DriverAsscoationName { get; set; }
        public string? KitchenName { get; set; }



        public long SystemOwner { get; set; }

    }
}
