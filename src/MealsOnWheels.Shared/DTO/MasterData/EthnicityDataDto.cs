using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public partial class EthnicityRequestDataDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public long? SystemOwner { get; set; }

    }

    public partial class EthnicityResponseDataDto
    {
        public long Id { get; set; }

        public string? Name { get; set; }

        public DateTime? CreatedDate { get; set; }

        public DateTime? ChangedDate { get; set; }

        public long? SystemOwner { get; set; }

        public long? SystemChangedBy { get; set; }
    }
}
