using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Report.Client;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using System.Globalization;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Data.Repository.Report.Client
{
    public class ClientReportRepository : MowRepository<MowClient>, IClientReportRepository
    {
        private readonly MowContext _context;

        public ClientReportRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;


        public async Task<List<ClientReportDto>> GetClientsByKitchenIdAsync(RequestIdDto kitchenId, CancellationToken ct)
        {
            var baseQuery =
                from t2 in _context.MowClients.AsNoTracking()
                join t1 in _context.MowClientKitchens.AsNoTracking() on t2.Id equals t1.MowClientId into t1Group
                from t1 in t1Group.DefaultIfEmpty()
                join t3 in _context.MowClientDhbs.AsNoTracking() on t2.Id equals t3.MowClientId into t3Group
                from t3 in t3Group.DefaultIfEmpty()
                join t4 in _context.MowDhbs.AsNoTracking() on t3.MowDhbId equals t4.Id into t4Group
                from t4 in t4Group.DefaultIfEmpty()
                join t5 in _context.MowClientRoutes.AsNoTracking() on t2.Id equals t5.MowClientId into t5Group
                from t5 in t5Group.DefaultIfEmpty()
                join t6 in _context.MowRoutes.AsNoTracking() on t5.MowRoutesId equals t6.Id into t6Group
                from t6 in t6Group.DefaultIfEmpty()
                join t7 in _context.MowClientEthnicity.AsNoTracking() on t2.Id equals t7.MowClientId into t7Group
                from t7 in t7Group.DefaultIfEmpty()
                join t8 in _context.MowEthnicities.AsNoTracking() on t7.MowEthnicityId equals t8.Id into t8Group
                from t8 in t8Group.DefaultIfEmpty()
                join t9 in _context.MowClientReferralSources.AsNoTracking() on t2.Id equals t9.MowClientId into t9Group
                from t9 in t9Group.DefaultIfEmpty()
                join t10 in _context.MowReferralSources.AsNoTracking() on t9.MowReferralSourceId equals t10.Id into t10Group
                from t10 in t10Group.DefaultIfEmpty()
                join t11 in _context.SmartqSubscriptions.AsNoTracking() on t2.UserId equals t11.ClientId into t11Group
                from t11 in t11Group.DefaultIfEmpty()
                join t12 in _context.MowKitchens.AsNoTracking() on t1.MowKitchenId equals t12.Id into t12Group
                from t12 in t12Group.DefaultIfEmpty()
                join t13 in _context.MowClientCities.AsNoTracking() on t2.Id equals t13.MowClientId into t13Group
                from t13 in t13Group.DefaultIfEmpty()
                join t14 in _context.MowCities.AsNoTracking() on t13.MowCityId equals t14.Id into t14Group
                from t14 in t14Group.DefaultIfEmpty()
                select new
                {
                    t2.UserId,
                    t2.IdOld,
                    t2.FirstName,
                    t2.LastName,
                    t2.Address1,
                    t2.Address2,
                    t2.Suburb,
                    t2.PhoneNumber,
                    t2.Gender,
                    t2.Dob,
                    t2.ReferralDate,
                    DhbName = t4.DhbName,
                    RouteName = t6.RouteName,
                    EthnicityName = t8.Name,
                    ReferrerName = t10.ReferrerName,
                    StartDate = t11.StartDate,
                    KitName = t12.KitName,
                    KitchenId = t1.MowKitchenId,
                    CityName = t14.Name,
                    ExitDate = t2.ExitDate
                };

            // Apply conditional filter
            if (kitchenId.Id > 0)
            {
                baseQuery = baseQuery.Where(x => x.KitchenId == kitchenId.Id);
            }
            else
            {
                baseQuery = baseQuery.Where(x => x.KitName != null && x.KitName != "All");
            }

            var rawData = await baseQuery.ToListAsync(ct);

            var grouped = rawData
                .GroupBy(g => new
                {
                    g.UserId,
                    g.IdOld,
                    g.FirstName,
                    g.LastName,
                    g.Address1,
                    g.Address2,
                    g.Suburb,
                    g.PhoneNumber,
                    g.Gender,
                    g.Dob,
                    g.ReferralDate,
                    g.DhbName,
                    g.RouteName,
                    g.ReferrerName,
                    g.StartDate,
                    g.KitName,
                    g.CityName
                })
                .Select(g => new ClientReportDto
                {
                    User_Id = g.Key.UserId!.Value,
                    Old_Id = g.Key.IdOld,
                    First_Name = (g.Key.FirstName ?? "").Replace("\n", " ").Trim(),
                    Last_Name = (g.Key.LastName ?? "").Replace("\n", " ").Trim(),
                    Address_1 = (g.Key.Address1 ?? "").Replace("\n", " ").Trim(),
                    Address_2 = (g.Key.Address2 ?? "").Replace("\n", " ").Trim(),
                    Suburb = (g.Key.Suburb ?? "").Replace("\n", " ").Trim(),
                    Phone_Number = (g.Key.PhoneNumber ?? "").Replace("\n", " ").Trim(),
                    Gender = (g.Key.Gender ?? "").Replace("\n", " ").Trim(),
                    DOB = g.Key.Dob.HasValue ? g.Key.Dob.Value.ToString("yyyy-MM-dd") : string.Empty,
                    Referral_Date = g.Key.ReferralDate.HasValue ? g.Key.ReferralDate.Value.ToString("yyyy-MM-dd") : string.Empty,
                    DHB_Name = (g.Key.DhbName ?? "").Replace("\n", " ").Trim(),
                    Route_Name = (g.Key.RouteName ?? "").Replace("\n", " ").Trim(),
                    Ethnicity_Names = string.Join(",", g.Select(x => x.EthnicityName).Where(n => !string.IsNullOrEmpty(n)).Distinct()),
                    Referral_Id = (g.Key.ReferrerName ?? "").Replace("\n", " ").Trim(),
                    Start_Date = g.Key.StartDate.HasValue ? g.Key.StartDate.Value.ToString("yyyy-MM-dd") : string.Empty,
                    Kitchen_Name = (g.Key.KitName ?? "").Replace("\n", " ").Trim(),
                    City = (g.Key.CityName ?? "").Replace("\n", " ").Trim(),
                    Status = g.Any(x => x.ExitDate != null) ? "Inactive" : "Active"
                })
                .ToList();

            return grouped;
        }

        public async Task<List<ClientReportDto>> GetDriverlistAssociationByKitchenIdAsync(RequestIdDto kitchenId, CancellationToken ct)
        {
            var exitReasonIds = new long[] { 36, 37, 39 };

            var baseQuery =
                from t2 in _context.MowClients.AsNoTracking()
                join t1 in _context.MowClientKitchens.AsNoTracking() on t2.Id equals t1.MowClientId into t1Group
                from t1 in t1Group.DefaultIfEmpty()
                join t3 in _context.MowClientDhbs.AsNoTracking() on t2.Id equals t3.MowClientId into t3Group
                from t3 in t3Group.DefaultIfEmpty()
                join t4 in _context.MowDhbs.AsNoTracking() on t3.MowDhbId equals t4.Id into t4Group
                from t4 in t4Group.DefaultIfEmpty()
                join t5 in _context.MowClientRoutes.AsNoTracking() on t2.Id equals t5.MowClientId into t5Group
                from t5 in t5Group.DefaultIfEmpty()
                join t6 in _context.MowRoutes.AsNoTracking() on t5.MowRoutesId equals t6.Id into t6Group
                from t6 in t6Group.DefaultIfEmpty()
                join t9 in _context.MowClientReferralSources.AsNoTracking() on t2.Id equals t9.MowClientId into t9Group
                from t9 in t9Group.DefaultIfEmpty()
                join t11 in _context.SmartqSubscriptions.AsNoTracking() on t2.UserId equals t11.ClientId into t11Group
                from t11 in t11Group.DefaultIfEmpty()
                join t12 in _context.MowKitchens.AsNoTracking() on t1.MowKitchenId equals t12.Id into t12Group
                from t12 in t12Group.DefaultIfEmpty()
                join t13 in _context.MowClientCities.AsNoTracking() on t2.Id equals t13.MowClientId into t13Group
                from t13 in t13Group.DefaultIfEmpty()
                join t14 in _context.MowCities.AsNoTracking() on t13.MowCityId equals t14.Id into t14Group
                from t14 in t14Group.DefaultIfEmpty()
                where t2.ExitResaonId == null || exitReasonIds.Contains(t2.ExitResaonId.Value)
                select new
                {
                    t2.UserId,
                    t2.IdOld,
                    t2.FirstName,
                    t2.LastName,
                    t2.Address1,
                    t2.Address2,
                    t2.Suburb,
                    DhbName = t4.DhbName,
                    RouteName = t6.RouteName,
                    KitName = t12.KitName,
                    KitchenId = t1.MowKitchenId,
                    CityName = t14.Name,
                    ExitDate = t2.ExitDate,
                    Sequence = t2.SequenceNo,
                };

            // Apply conditional filter
            if (kitchenId.Id > 0)
            {
                baseQuery = baseQuery.Where(x => x.KitchenId == kitchenId.Id);
            }
            else
            {
                baseQuery = baseQuery.Where(x => x.KitName != null && x.KitName != "All");
            }

            baseQuery = baseQuery
                .OrderBy(x => x.KitName)
                .ThenBy(x => x.DhbName)
                .ThenBy(x => x.RouteName)
                .ThenBy(x => x.Sequence);

            var rawData = await baseQuery.ToListAsync(ct);

            var grouped = rawData
                .GroupBy(g => new
                {
                    g.UserId,
                    g.FirstName,
                    g.LastName,
                    g.Address1,
                    g.Address2,
                    g.Suburb,
                    g.DhbName,
                    g.RouteName,
                    g.KitName,
                    g.CityName,
                    g.Sequence
                })
                .Select(g => new ClientReportDto
                {
                    User_Id = g.Key.UserId!.Value,
                    Sequence = g.Key.Sequence!.Value,
                    First_Name = (g.Key.FirstName ?? "").Replace("\n", " ").Trim(),
                    Last_Name = (g.Key.LastName ?? "").Replace("\n", " ").Trim(),
                    Address_1 = (g.Key.Address1 ?? "").Replace("\n", " ").Trim(),
                    Address_2 = (g.Key.Address2 ?? "").Replace("\n", " ").Trim(),
                    Suburb = (g.Key.Suburb ?? "").Replace("\n", " ").Trim(),
                    DHB_Name = (g.Key.DhbName ?? "").Replace("\n", " ").Trim(),
                    Route_Name = (g.Key.RouteName ?? "").Replace("\n", " ").Trim(),
                    Kitchen_Name = (g.Key.KitName ?? "").Replace("\n", " ").Trim(),
                    City = (g.Key.CityName ?? "").Replace("\n", " ").Trim(),
                    Status = g.Any(x => x.ExitDate != null) ? "Inactive" : "Active"
                })
                .ToList();

            return grouped;
        }



        public async Task<List<ExceptionReportDto>> GetExceptionListingByKitchenIdAsync(RequestIdDto request, CancellationToken ct)
        {
            var exceptionDate = DateOnly.ParseExact(request.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture);
            string fromDate = exceptionDate.ToString("yyyy-MM-dd") ?? "";
            var kitId = new MySqlParameter("@kitId", request.Id);
            var toDateParam = new MySqlParameter("@date", fromDate);
            var result = await _context.Set<ExceptionReportDto>()
                .FromSqlRaw(MealName.ExceptionListCall.GetDescription(), kitId, toDateParam)
                .ToListAsync();

            return result;

        }


    }
}
