using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MealsOnWheels.Shared.DTO.Client
{
    public class ClientDetailRequestDto
    {
        public long Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Title { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? Suburb { get; set; }
        public string? Zipcode { get; set; }
        public string? EmailId { get; set; }
        public string? PhoneNumber { get; set; }
        public string? DeliveryInstruction { get; set; }
        public string? EmergencyNumber { get; set; }
        public string? OracleId { get; set; }
        public int? SequenceNo { get; set; }
        public long? SystemOwner { get; set; }
        public bool? Accident { get; set; }
        public DateTime? ACCDate { get; set; }
        public DateTime? ACCToDate { get; set; }
        public string? ACCQuotenumber { get; set; }

        // Additional Info
        public string? NhiNo { get; set; }
        public string? AccountEmail { get; set; }
        public string? HearingDetails { get; set; }
        public string? SightDetails { get; set; }
        public string? MobilityDetails { get; set; }
        public DateTime? Dob { get; set; }
        public string? IdOld { get; set; }
        public DateTime? ReferralDate { get; set; }
        public string? AccountContact { get; set; }
        public string? AccountAddress { get; set; }
        public string? Gender { get; set; }

        // Associations
        public long? MowCityId { get; set; }
        public long? MowDhbId { get; set; }
        public long? MowRoutesId { get; set; }
        public long? MowKitchenId { get; set; }
        public long? MowEthnicityId { get; set; }
        public long? MowRefferalId { get; set; }
        public string? CityName { get; set; }
        public long? UserId { get; set; }
        public string? SapId { get; set; }
        public string? EmergencyName { get; set; }
        public string? EmergencyContactRelationship { get; set; }
    }
}
