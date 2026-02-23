using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Dashboard;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Data.MOWModels;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;
namespace MealsOnWheels.Data.Repository.Dashboard
{
    public class DashboardRepository : MowRepository<ClientSummary>, IDashboardRepository
    {
        private readonly MowContext _context;
        public DashboardRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;
        public async Task<ClientSummary> GetClientSummaryDetails(CancellationToken ct)
        {
            var today = DateTime.Today;
            var summary = await (from s in _context.SmartqSubscriptions
                                 join c in _context.MowClients on s.ClientId equals c.UserId
                                 where s.StartDate != null
                                 group new { s, c } by 1 into g
                                 select new ClientSummary
                                 {
                                     ActiveClients = g.Count(x =>x.s.StartDate <= today && (x.s.EndDate == null || x.s.EndDate >= today) && x.c.ExitResaonId == null),
                                     ClientsJoinedToday = g.Count(x =>x.s.StartDate.HasValue && x.s.StartDate.Value.Date == today),
                                     ClientsExitedToday = g.Count(x =>x.s.EndDate.HasValue && x.s.EndDate.Value.Date == today)
                                 })
                                .FirstOrDefaultAsync(ct) ?? new ClientSummary();
            return summary;
        }
        public async Task<List<MowClient>> GetNewClients(CancellationToken ct)
        {
            int recentClientsCount = (int)CommonEnums.RecentClientsCount;
            var clientList = await (
                             from client in _context.MowClients
                             join clientCity in _context.MowClientCities on client.Id equals clientCity.MowClientId
                             join city in _context.MowCities on clientCity.MowCityId equals city.Id
                             orderby client.Id descending
                             select new MowClient
                             {
                                 Id = client.Id,
                                 UserId = client.UserId,
                                 FirstName = client.FirstName,
                                 LastName = client.LastName,
                                 Address1 = client.Address1,
                                 Suburb = client.Suburb,
                                 CityName = city.Name
                             }
                             ).Take(recentClientsCount).ToListAsync(ct);
            return clientList;
        }
        public async Task<MealSummary> GetMealSummaryByKitchen(long id, CancellationToken ct)
        {
            var todayString = DateTime.Today.ToString("yyyy-MM-dd");
            var summary = await (
                from item in _context.SmartqOrderItems
                join meal in _context.MowMealTypes
                    on item.MealTypeId equals meal.MealId into mealJoin
                from meal in mealJoin.DefaultIfEmpty()
                where item.KitId == id
                    && item.OrderDate == todayString
                group new { item, meal } by 1 into g
                select new MealSummary
                {
                    StandardMealCount = g.Sum(x => string.Equals(x.meal.ShortName, MealShortName.StandardMeal.GetDescription(), StringComparison.OrdinalIgnoreCase) ? (x.item.Quantity ?? 0) : 0),
                    StandardDessertCount = g.Sum(x => string.Equals(x.meal.ShortName, MealShortName.StandardDessert.GetDescription(), StringComparison.OrdinalIgnoreCase) ? (x.item.Quantity ?? 0) : 0),
                    SpecialMealCount = g.Sum(x => string.Equals(x.meal.ShortName, MealShortName.SpecialMeal.GetDescription(), StringComparison.OrdinalIgnoreCase) ? (x.item.Quantity ?? 0) : 0),
                    SpecialDessertCount = g.Sum(x => string.Equals(x.meal.ShortName, MealShortName.SpecialDessert.GetDescription(), StringComparison.OrdinalIgnoreCase) ? (x.item.Quantity ?? 0) : 0),
                    FrozenSpecialMealCount = g.Sum(x => string.Equals(x.meal.ShortName, MealShortName.FrozenSpecialMeal.GetDescription(), StringComparison.OrdinalIgnoreCase) ? (x.item.Quantity ?? 0) : 0),
                    FrozenSpecialDessertCount = g.Sum(x => string.Equals(x.meal.ShortName, MealShortName.FrozenSpecialDessert.GetDescription(), StringComparison.OrdinalIgnoreCase) ? (x.item.Quantity ?? 0) : 0),
                }
            ).FirstOrDefaultAsync(ct);
            return summary ?? new MealSummary();
        }
    }
}
