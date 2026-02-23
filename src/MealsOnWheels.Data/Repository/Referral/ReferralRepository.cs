using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Referral;
using MealsOnWheels.Data.MOWModels;
using MealsOnWheels.Shared.DTO.Referral;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace MealsOnWheels.Data.Repository.Referral
{
    public class ReferralRepository : MowRepository<MowDhbReferralForm>, IReferralRepository
    {
        private readonly MowContext context;

        public ReferralRepository(MowContext dbContext) : base(dbContext)
        {
            context = dbContext;
        }

        public async Task<long> CreateOrUpdateReferral(ReferralFormDto entity, CancellationToken ct)
        {
            try
            {
                // Check for duplicate EmailId
                //if (await IsDuplicateReferralName(entity.EmailId, entity.MoWId, ct)) return -1; // Indicate duplicate EmailId

                // Retrieve existing entity or create a new one
                var model = await GetOrCreateReferralEntity(entity.MoWId, ct);

                // Update entity properties
                UpdateReferralProperties(model, entity);

                if (model.MoWId == 0)
                {
                    model.MoWId = await GetLastReferralMowId();
                    model.CreatedDate = DateTime.Now;
                    await Add(model, ct); // Create new entity
                }
                else
                {
                    model.ModifiedDate = DateTime.Now;
                    await Update(model, ct); // Update existing entity
                }

                await context.SaveChangesAsync(ct);
                return model.MoWId;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0; // Indicate failure
            }
        }

        // Helper method to check for duplicate ReferralName
        private async Task<bool> IsDuplicateReferralName(string EmailId, long id, CancellationToken ct)
        {
            return await context.MowDhbReferralForms
                .AnyAsync(d => d.EmailId == EmailId && d.MoWId != id, ct);
        }

        // Helper method to retrieve or create a new Referral entity
        private async Task<MowDhbReferralForm> GetOrCreateReferralEntity(long id, CancellationToken ct)
        {
            return await context.MowDhbReferralForms
                .FirstOrDefaultAsync(d => d.MoWId == id, ct) ?? new MowDhbReferralForm();
        }

        // Helper method to update Referral properties
        private static void UpdateReferralProperties(MowDhbReferralForm model, ReferralFormDto data)
        {
            model.Title = data.Title;
            model.FirstName = data.FirstName;
            model.LastName = data.LastName;
            model.AddressLine1 = data.AddressLine1;
            model.AddressLine2 = data.AddressLine2;
            model.Suburb = data.Suburb;
            model.City = data.City;
            model.Zipcode = data.Zipcode;
            model.EmailId = data.EmailId;
            model.PhoneNumber = data.PhoneNumber;
            model.EmergencyContactNumber = data.EmergencyContactNumber;
            model.Dhb = data.Dhb;
            model.Kitchen = data.Kitchen;
            model.DeliveryInstructions = data.DeliveryInstructions;
            model.Gender = data.Gender;
            model.DateOfBirth = data.DateOfBirth;
            model.Ethnicity = data.Ethnicity;
            model.NhiNo = data.NhiNo;
            model.ReferrerId = data.ReferrerId;
            model.ReferralDate = data.ReferralDate;
            model.AccountEmail = data.AccountEmail;
            model.AccountContact = data.AccountContact;
            model.AccountAddress = data.AccountAddress;
            model.HearingDetails = data.HearingDetails;
            model.SightDetails = data.SightDetails;
            model.MobilityDetails = data.MobilityDetails;
            model.AltName = data.AltName;
            model.AltEmail = data.AltEmail;
            model.AltContact = data.AltContact;
            model.AltAddress = data.AltAddress;
            model.AltReferralDate = data.AltReferralDate;
            model.AltRegion = data.AltRegion;
            model.AltKitchen = data.AltKitchen;
            model.AltRoute = data.AltRoute;
            model.AltAdviceAboutCost = data.AltAdviceAboutCost;
            model.AltReferredByAco = data.AltReferredByAco;
            model.AltClaimNumber = data.AltClaimNumber;
            model.AltPONumber = data.AltPONumber;
            model.AltStartDate = data.AltStartDate;
            model.AltEndDate = data.AltEndDate;
            model.AltGender = data.AltGender;
            model.AltDateOfBirth = data.AltDateOfBirth;
            
            model.ReferralStats = data.ReferralStats;
            model.DateOfFirstDelivery = data.DateOfFirstDelivery;
            model.DateOfLastDelivery = data.DateOfLastDelivery;
            model.DaysRequired = data.DaysRequired;
            model.FoodAllergies = data.FoodAllergies;
            model.Specify = data.Specify;
            model.HotMealTypeStandard = data.HotMealTypeStandard;
            model.HotMealTypeVegetarian = data.HotMealTypeVegetarian;
            model.DessertType = data.DessertType;
            model.MealPreparation = data.MealPreparation;
            model.ClientPreference = data.ClientPreference;
            model.ReferredByAcc = data.ReferredByAcc;
            model.NameOfAccountHolder = data.NameOfAccountHolder;
            model.NameOfBank = data.NameOfBank;
            model.BranchOfBank = data.BranchOfBank;
            model.BankOfAddress = data.BankOfAddress;
            model.BankAccountNumber = data.BankAccountNumber;
            model.CreatedBy = data.CreatedBy;
            model.ModifiedBy = data.ModifiedBy;
            model.Status = data.Status;
        }

        private async Task<long> GetLastReferralMowId()
        {
            if (await context.MowDhbReferralForms.AnyAsync())
            {
                return (await context.MowDhbReferralForms
                    .OrderByDescending(d => d.MoWId)
                    .Select(x => x.MoWId)
                    .FirstOrDefaultAsync()) + 1;
            }

            return 1; // If no records exist
        }

    }
}
