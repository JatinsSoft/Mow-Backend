using System.ComponentModel.DataAnnotations.Schema;

namespace MealsOnWheels.Data.MowModels;

public partial class MowClient
{
    public long Id { get; set; }

    public string? EmailId { get; set; }

    public string? OracleId { get; set; }

    public DateTime? ChangedDate { get; set; }

    public DateTime? CreatedDate { get; set; }

    public string? MobilityDetails { get; set; }
    
    public string? Address1 { get; set; }

    public string? Gender { get; set; }

    public string? Address2 { get; set; }

    public string? DeliveryInstruction { get; set; }

    public string? HearingDetails { get; set; }

    public string? NhiNo { get; set; }

    public string? AccountEmail { get; set; }

    public bool? Accident { get; set; }

    public long? SystemChangedBy { get; set; }

    public string? FirstName { get; set; }

    public string? SightDetails { get; set; }

    public string? IdOld { get; set; }

    public string? LastName { get; set; }

    public DateTime? ReferralDate { get; set; }

    public string? Zipcode { get; set; }

    public string? AccountContact { get; set; }

    public DateTime? Dob { get; set; }

    public long? SystemOwner { get; set; }

    public string? FullName { get; set; }

    public string? EmergencyNumber { get; set; }

    public string? Suburb { get; set; }

    public string? AccountAddress { get; set; }

    public string? PhoneNumber { get; set; }

    public int? SequenceNo { get; set; }

    public string? Title { get; set; }

    public long? ExitResaonId { get; set; }

    public DateTime? ExitDate { get; set; }

    public bool? SeqnoVis { get; set; }

    public long? UserId { get; set; }

    public string? SubscriptionUrl { get; set; }
    public string? MealhistoryUrl { get; set; }
  
    public string? ExceptionUrl { get; set; }

    public bool? City { get; set; }

    public DateTime? ReferralFutureDate { get; set; }

    public DateTime? DummyModified { get; set; }
    [NotMapped]
    public string? CityName { get; set; }

    public DateTime? ACCDate { get; set; }
    public string? ACCQuotenumber { get; set; }
    public DateTime? ModifyDate { get; set; }
    public string? SapId { get; set; }
    public DateTime? ACCToDate { get; set; }
    public string? EmergencyContactName { get; set; }
    public string? EmergencyRelationship { get; set; }

}
