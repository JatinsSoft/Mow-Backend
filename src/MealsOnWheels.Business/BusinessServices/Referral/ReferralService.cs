using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Common;
using MealsOnWheels.Business.IBusinessServices.Referral;
using MealsOnWheels.Data.IRepository.Referral;
using MealsOnWheels.Shared.DTO.Referral;
using MealsOnWheels.Shared.OperationResult;
using Microsoft.AspNetCore.Hosting;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;

namespace MealsOnWheels.Business.BusinessServices.Referral
{
    public class ReferralService(IReferralRepository referralRepository, IMapper mapper, ICommonService _commonService, IWebHostEnvironment env) : IReferralService
    {
        public async Task<ServiceOperationResult<long>> CreateOrUpdateReferral(ReferralFormDto entity, CancellationToken ct)
        {
            var result = await referralRepository.CreateOrUpdateReferral(mapper.Map<ReferralFormDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessages.EmailId.GetDescription() : string.Empty);
            return data;
        }

        public  ServiceOperationResult<byte[]?> GeneratePdf(ReferralFormDto formData, CancellationToken ct)
        {
            var generatedPdf = GenerateReferralFormPdf(formData, ct);

            if (generatedPdf != null && generatedPdf.Length > 0)
            {
                return ServiceOperationResult.CreateWithSuccess<byte[]?>(generatedPdf, string.Empty);
            }
            else
            {
                return ServiceOperationResult.CreateWithSuccess<byte[]?>(null, ResponseMessages.Failed.GetDescription());
            }
        }

        private byte[]? GenerateReferralFormPdf(ReferralFormDto formData, CancellationToken ct)
        {
            if (formData == null)
                return null;

            var fullPath = Path.Combine(env.ContentRootPath, "StaticHtmlFile", "ReferralPdfDoc", "referralform_Pdf_doc.html");
            fullPath = fullPath.Replace("\\", "/");
            string content = File.ReadAllText(fullPath);
            content = content.Replace("{*Title*}", formData.Title);
            content = content.Replace("{*FirstName*}", formData.FirstName);
            content = content.Replace("{*Surname*}", formData.LastName);
            content = content.Replace("{*AddressLine1*}", formData.AddressLine1);
            content = content.Replace("{*AddressLine2*}", formData.AddressLine2);
            content = content.Replace("{*City*}", formData.City);
            content = content.Replace("{*Postcode*}", formData.Zipcode);
            content = content.Replace("{*Phone*}", formData.PhoneNumber);
            content = content.Replace("{*Emergencycontact*}", formData.EmergencyContactNumber);
            content = content.Replace("{*EmergencyPhone*}", formData.AltContact);
            content = content.Replace("{*NHINo*}", formData.NhiNo);
            content = content.Replace("{*ReferralStats*}", formData.ReferralStats);
            content = content.Replace("{*Ethnicity*}", formData.Ethnicity);
            content = content.Replace("{*Suburb*}", formData.Suburb);
            content = content.Replace("{*DateOfFirstDelivery*}", formData.DateOfFirstDelivery?.ToString("MM/dd/yyyy"));
            content = content.Replace("{*DateOfLastDelivery*}", formData.DateOfLastDelivery?.ToString("MM/dd/yyyy"));
            content = content.Replace("{*DaysRequired*}", formData.DaysRequired);
            content = content.Replace("{*FoodAllergies*}", formData.FoodAllergies);
            content = content.Replace("{*Specify*}", formData.Specify);
            content = content.Replace("{*HotMealTypeStandard*}", formData.HotMealTypeStandard);
            content = content.Replace("{*HotMealTypeVegetarian*}", formData.HotMealTypeVegetarian);
            content = content.Replace("{*DessertType*}", formData.DessertType);
            content = content.Replace("{*MealPreparation*}", formData.MealPreparation);
            content = content.Replace("{*ClientPreference*}", formData.ClientPreference);
            content = content.Replace("{*DeliveryInstructions*}", formData.DeliveryInstructions);
            content = content.Replace("{*Hearing*}", formData.HearingDetails);
            content = content.Replace("{*Sight*}", formData.SightDetails);
            content = content.Replace("{*Mobility*}", formData.MobilityDetails);
            content = content.Replace("{*Name*}", formData.AltName);
            content = content.Replace("{*AccountEmail*}", formData.AccountEmail);
            content = content.Replace("{*AccountContact*}", formData.AccountContact);
            content = content.Replace("{*AccountAddress*}", formData.AccountAddress);
            content = content.Replace("{*ReferrerID*}", formData.ReferrerId);
            content = content.Replace("{*ReferralDate*}", formData.ReferralDate?.ToString("MM/dd/yyyy"));
            content = content.Replace("{*Region*}", formData.AltRegion);
            content = content.Replace("{*DateOfBirth*}", formData.AltDateOfBirth?.ToString("MM/dd/yyyy"));
            content = content.Replace("{*Kitchen*}", formData.Kitchen);
            content = content.Replace("{*Route*}", formData.AltRoute);
            content = content.Replace("{*Gender*}", formData.Gender);
            content = content.Replace("{*MealsOnWheelsServiceCost*}", formData.AltAdviceAboutCost);
            content = content.Replace("{*IsReferredByACC*}", formData.ReferredByAcc);
            content = content.Replace("{*ClaimNumber*}", formData.AltClaimNumber);
            content = content.Replace("{*StartDate*}", formData.AltStartDate?.ToString("MM/dd/yyyy"));
            content = content.Replace("{*EndDate*}", formData.AltEndDate?.ToString("MM/dd/yyyy"));
            content = content.Replace("{*PONumber*}", formData.AltPONumber);



            var pdf = _commonService.PdfGenerator(content, false);
            return pdf != null && pdf.Length > 0 ? pdf : null;

        }


    }
}
