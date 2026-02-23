using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.MasterData
{
    public class CityRequestDto
    {
        public long Id { get; set; }
        public string? Name { get; set; }
        public string? Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public long? SystemOwner { get; set; }

    }
   
}
