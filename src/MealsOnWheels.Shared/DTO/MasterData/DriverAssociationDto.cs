using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class DriverAssociationDto    {
        public long Id { get; set; }
        public long? DaId { get; set; }
        public string? Name { get; set; }
        public decimal? DeliveryCost { get; set; }
        public string? Driver1Name { get; set; }
        public string? Driver1Email { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemOwner { get; set; }
        public long? SystemChangedBy { get; set; }
        public string? Driver2Cno { get; set; }
        public string? Driver1ContactNo { get; set; }
        public string? Driver2Name { get; set; }
        public string? Driver2Email { get; set; }

    }
    public class DriverAssociationResponseDto
    {
        public long Id { get; set; }
        public long? DaId { get; set; }
        public string? Name { get; set; }
        public decimal? DeliveryCost { get; set; }
        public string? Driver1Name { get; set; }
        public string? Driver1Email { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemOwner { get; set; }
        public string? Driver2Cno { get; set; }
        public string? Driver1ContactNo { get; set; }
        public string? Driver2Name { get; set; }
        public string? Driver2Email { get; set; }
        public long? SystemChangedBy { get; set; }
    }
}
