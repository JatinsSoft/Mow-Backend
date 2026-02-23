using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Client;
using MealsOnWheels.Data.Models.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Data.MOWModels;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.DTO.Request.Client;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Reflection;

namespace MealsOnWheels.Data.Repository.Client
{
    public class ClientRepository : MowRepository<MowClient>, IClientRepository
    {
        private readonly MowContext _context;
        public ClientRepository(MowContext dbContext) : base(dbContext) => _context = dbContext;

        public async Task<List<MowClient>> GetClientList(CustomData? customData, CancellationToken ct)
        {
            var clientList = await _context.MowClients
                .Where(c => c.Id == customData!.Id)
                .Select(c => new MowClient
                {
                    OracleId = c.OracleId,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Address1 = c.Address1,
                    Suburb = c.Suburb,
                    City = c.City,
                    SapId = c.SapId
                }).ToListAsync(ct);

            return clientList;
        }

        public async Task<(IList<ClientDetailsResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search);
            var paginationInformation = new PaginationInformation(await query.CountAsync(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        public IQueryable<ClientDetailsResponseDto> BuildTemplateSearchQuery(string? search)
        {
            var loweredTrimmed = search?.ToLower() ?? "";

            var results = (
                from m in _context.MowClients
                join m0 in _context.MowClientCities on m.Id equals m0.MowClientId
                join m1 in _context.MowCities on m0.MowCityId equals m1.Id
                let userIdStr = m.UserId!.ToString()!.ToLower()
                let firstName = m.FirstName!.ToLower()
                let lastName = m.LastName!.ToLower()
                let phone = m.PhoneNumber!.ToLower()
                let address = m.Address1!.ToLower()
                where userIdStr.Contains(loweredTrimmed)
                   || firstName.Contains(loweredTrimmed)
                   || lastName.Contains(loweredTrimmed)
                   || phone.Contains(loweredTrimmed)
                   || address.Contains(loweredTrimmed)
                select new
                {
                    Client = new ClientDetailsResponseDto
                    {
                        Id = m.Id,
                        UserId = m.UserId,
                        FirstName = m.FirstName,
                        LastName = m.LastName,
                        Address1 = m.Address1,
                        Suburb = m.Suburb,
                        CityName = m1.Name,
                        PhoneNumber = m.PhoneNumber
                    },
                    Rank =
                        (userIdStr == loweredTrimmed ? 3 : 0) +
                        (firstName == loweredTrimmed ? 3 : 0) +
                        (lastName == loweredTrimmed ? 3 : 0) +
                        (phone == loweredTrimmed ? 3 : 0) +
                        (address == loweredTrimmed ? 3 : 0) +
                        (userIdStr.StartsWith(loweredTrimmed) ? 2 : 0) +
                        (firstName.StartsWith(loweredTrimmed) ? 2 : 0) +
                        (lastName.StartsWith(loweredTrimmed) ? 2 : 0) +
                        (phone.StartsWith(loweredTrimmed) ? 2 : 0) +
                        (address.StartsWith(loweredTrimmed) ? 2 : 0) +
                        (userIdStr.Contains(loweredTrimmed) ? 1 : 0) +
                        (firstName.Contains(loweredTrimmed) ? 1 : 0) +
                        (lastName.Contains(loweredTrimmed) ? 1 : 0) +
                        (phone.Contains(loweredTrimmed) ? 1 : 0) +
                        (address.Contains(loweredTrimmed) ? 1 : 0),
                    ModifyDate = m.ModifyDate
                }
            )
            .OrderByDescending(x => x.ModifyDate)  // Primary sort
            .ThenByDescending(x => x.Rank)         // Secondary sort
            .ThenBy(x => x.Client.FirstName)
            .Select(x => x.Client);
            return results;
        }

<<<<<<< HEAD

=======
       
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        public async Task<long> CreateOrUpdateClient(ClientDetailRequestDto entity, CancellationToken ct)
        {
            try
            {
                if (await IsDuplicatedOracelIdName(entity.OracleId, entity.UserId ?? 0, ct))
                {
                    return -1;
                }

                MowClient? model = null;
                bool isNew = false;

                if (entity.Id > 0)
                {
<<<<<<< HEAD

=======
                
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                    model = await _context.MowClients.FirstOrDefaultAsync(d => d.Id == entity.Id, ct);
                }

                if (model == null)
                {
<<<<<<< HEAD

=======
                   
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                    model = new MowClient();
                    isNew = true;
                }

                MapClientDetails(model, entity);
                MapAdditionalInfo(model, entity);

                if (isNew)
                {
                    model.CreatedDate = DateTime.Now;
                    await Add(model, ct);
                }
                else
                {
<<<<<<< HEAD

=======
                  
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                    _context.MowClients.Attach(model);
                    _context.Entry(model).State = EntityState.Modified;
                }

<<<<<<< HEAD
                await _context.SaveChangesAsync(ct);


=======
                await _context.SaveChangesAsync(ct); 

             
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                await AddOrUpdateClientAssociations(entity, model.Id, ct);
                await AddOrUpdateAdditionalInfoAssociations(entity, model.Id, ct);
                await _context.SaveChangesAsync(ct);

                var clientData = await _context.MowClients.FirstOrDefaultAsync(d => d.Id == model.Id, ct) ?? new MowClient();

                return clientData.UserId ?? 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                throw;
            }
        }

        private async Task<bool> IsDuplicatedOracelIdName(string? client, long id, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(client))
            {
                return false;
            }

            return await _context.MowClients
                .AnyAsync(d => d.OracleId == client && d.UserId != id, ct);
        }

        private static void MapClientDetails(MowClient model, ClientDetailRequestDto entity)
        {
            model.FirstName = entity.FirstName;
            model.LastName = entity.LastName;
            model.Id = entity.Id;
            model.Title = entity.Title;
            model.Address1 = entity.Address1;
            model.EmailId = entity.EmailId;
            model.SystemOwner = entity.SystemOwner;
            model.Zipcode = entity.Zipcode;
            model.PhoneNumber = entity.PhoneNumber;
            model.Address2 = entity.Address2;
            model.Suburb = entity.Suburb;
            model.DeliveryInstruction = entity.DeliveryInstruction;
            model.EmergencyNumber = entity.EmergencyNumber;
            model.ChangedDate = DateTime.Now;
            model.OracleId = entity.OracleId;
            model.SequenceNo = entity.SequenceNo;
            model.ACCDate = entity.ACCDate;
            model.ACCQuotenumber = entity.ACCQuotenumber;
            model.Accident = entity.Accident;
            model.ModifyDate = DateTime.Now;
            model.SapId = entity.SapId;
            model.ACCToDate = entity.ACCToDate;
            model.EmergencyContactName = entity.EmergencyName;
            model.EmergencyRelationship = entity.EmergencyContactRelationship;
            model.FullName = entity.FirstName + " " + entity.LastName;


        }

        private static void MapAdditionalInfo(MowClient model, ClientDetailRequestDto entity)
        {
            model.NhiNo = entity.NhiNo;
            model.Id = entity.Id;
            model.SystemOwner = entity.SystemOwner;
            model.AccountEmail = entity.AccountEmail;
            model.HearingDetails = entity.HearingDetails;
            model.SightDetails = entity.SightDetails;
            model.MobilityDetails = entity.MobilityDetails;
            model.Dob = entity.Dob;
            model.IdOld = entity.IdOld;
            model.ReferralDate = entity.ReferralDate;
            model.AccountContact = entity.AccountContact;
            model.AccountAddress = entity.AccountAddress;
            model.Gender = entity.Gender;
            model.ModifyDate = DateTime.Now;

        }

        private async Task AddOrUpdateClientAssociations(ClientDetailRequestDto entity, long clientId, CancellationToken ct)
        {
            if (entity.MowCityId > 0)
            {
                await AddOrUpdateAssociation<MowClientCity>(_context.MowClientCities, clientId, entity.MowCityId.Value, ct);
            }

            if (entity.MowDhbId > 0)
            {
                await AddOrUpdateAssociation<MowClientDhb>(_context.MowClientDhbs, clientId, entity.MowDhbId.Value, ct);
            }

            if (entity.MowRoutesId > 0)
            {
                await AddOrUpdateAssociation<MowClientRoute>(_context.MowClientRoutes, clientId, entity.MowRoutesId.Value, ct);
            }

            if (entity.MowKitchenId > 0)
            {
                await AddOrUpdateAssociation<MowClientKitchen>(_context.MowClientKitchens, clientId, entity.MowKitchenId.Value, ct);

            }
        }

        private async Task AddOrUpdateAdditionalInfoAssociations(ClientDetailRequestDto entity, long clientId, CancellationToken ct)
        {
            if (entity.MowRefferalId.HasValue && entity.MowRefferalId > 0)
            {
                await AddOrUpdateAssociation<MowClientReferralSource>(_context.MowClientReferralSources, clientId, entity.MowRefferalId.Value, ct);
            }

            if (entity.MowEthnicityId > 0)
            {
                await AddOrUpdateAssociation<MowClientEthnicity>(_context.MowClientEthnicity, clientId, entity.MowEthnicityId.Value, ct);
            }
        }

        private static async Task AddOrUpdateAssociation<T>(DbSet<T> dbSet, long clientId, long associationId, CancellationToken ct) where T : class, new()
        {
            var existingAssociations = await dbSet
                .Where(e => EF.Property<long>(e, "MowClientId") == clientId)
                .ToListAsync(ct);

            if (existingAssociations.Any())
            {
                dbSet.RemoveRange(existingAssociations);
<<<<<<< HEAD

=======
              
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            }

            var newAssociation = new T();
            typeof(T).GetProperty("MowClientId")?.SetValue(newAssociation, clientId);

            var associationProp = typeof(T)
                .GetProperties()
                .FirstOrDefault(p => p.Name != "MowClientId" && p.Name.StartsWith("Mow") && p.PropertyType == typeof(long));

            if (associationProp != null)
            {
                associationProp.SetValue(newAssociation, associationId);
            }
            else
            {
                throw new InvalidOperationException($"Could not find a valid association property for type {typeof(T).Name}");
            }

            await dbSet.AddAsync(newAssociation, ct);
        }




        public async Task<long> CreateOrUpdateMealDetails(ClientMealDetailsDto entity, CancellationToken ct)
        {
            try
            {
                ValidateMealSubscriptionItems(entity);
                var clientId = entity.MealSubscriptionItems![0].ClientId;

                // Fetch existing items
                var existingItemsDict = await FetchExistingSubscriptionItems(clientId, entity.MealSubscriptionItems, ct);

                // Process new and updated items
                var (newItems, updatedItems) = ProcessSubscriptionItems(entity.MealSubscriptionItems, existingItemsDict);

                // Save new and updated items
                await SaveSubscriptionItems(newItems, updatedItems, ct);

                // Handle subscription
                await HandleSubscription(entity.MealSubscription, ct);

                return clientId ?? 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
        private void ValidateMealSubscriptionItems(ClientMealDetailsDto entity)
        {
            if (entity.MealSubscriptionItems == null || !entity.MealSubscriptionItems.Any())
            {
                throw new ArgumentException("No subscription items provided.");
            }
        }
        private async Task<Dictionary<string, SmartqSubscriptionItem>> FetchExistingSubscriptionItems(
                long? clientId,
                List<MealSubscriptionItemDto> mealSubscriptionItems,
                CancellationToken ct)
        {
            var mealCategories = mealSubscriptionItems.Select(i => i.MealCategory).ToList();

            var existingItems = await _context.SmartqSubscriptionItems
                .Where(d => d.ClientId == clientId && mealCategories.Contains(d.MealCategory))
                .ToListAsync(ct);

            return existingItems.ToDictionary(e => e.MealCategory!);
        }

        private (List<SmartqSubscriptionItem> newItems, List<SmartqSubscriptionItem> updatedItems) ProcessSubscriptionItems(
                            List<MealSubscriptionItemDto> mealSubscriptionItems,
                            Dictionary<string, SmartqSubscriptionItem> existingItemsDict)
        {
            var newItems = new List<SmartqSubscriptionItem>();
            var updatedItems = new List<SmartqSubscriptionItem>();

            foreach (var item in mealSubscriptionItems)
            {
                if (!existingItemsDict.TryGetValue(item.MealCategory!, out var existingItem))
                {
                    // New item
                    newItems.Add(new SmartqSubscriptionItem
                    {
                        ClientId = item.ClientId,
                        MealCategory = item.MealCategory,
                        MealTypeId = item.MealTypeId,
                        SpecialInstructionIds = item.SpecialInstructionIds,
                        Details = item.Details,
                        Monday = item.Monday,
                        Tuesday = item.Tuesday,
                        Wednesday = item.Wednesday,
                        Thursday = item.Thursday,
                        Friday = item.Friday,
                        Saturday = item.Saturday,
                        Sunday = item.Sunday,
                        CustomId = item.CustomId
                    });
                }
                else
                {
                    // Update existing item
                    existingItem.MealTypeId = item.MealTypeId;
                    existingItem.SpecialInstructionIds = item.SpecialInstructionIds;
                    existingItem.Details = item.Details;
                    existingItem.Monday = item.Monday;
                    existingItem.Tuesday = item.Tuesday;
                    existingItem.Wednesday = item.Wednesday;
                    existingItem.Thursday = item.Thursday;
                    existingItem.Friday = item.Friday;
                    existingItem.Saturday = item.Saturday;
                    existingItem.Sunday = item.Sunday;
                    existingItem.CustomId = item.CustomId;
                    updatedItems.Add(existingItem);
                }
            }

            return (newItems, updatedItems);
        }

        private async Task SaveSubscriptionItems(
                        List<SmartqSubscriptionItem> newItems,
                        List<SmartqSubscriptionItem> updatedItems,
                        CancellationToken ct)
        {
            if (newItems.Any())
            {
                await _context.SmartqSubscriptionItems.AddRangeAsync(newItems, ct);
            }

            if (updatedItems.Any())
            {
                _context.SmartqSubscriptionItems.UpdateRange(updatedItems);
            }
            await _context.SaveChangesAsync(ct);
        }
        private async Task HandleSubscription(MealSubscriptionDto? mealSubscription, CancellationToken ct)
        {
            if (mealSubscription == null)
            {
                return;
            }

            var existingSubscription = await _context.SmartqSubscriptions
                .FirstOrDefaultAsync(d => d.ClientId == mealSubscription.ClientId, ct);
            MowClient mowClient = await _context.MowClients.FirstOrDefaultAsync(d => d.UserId == mealSubscription.ClientId, ct) ?? new MowClient();
            mowClient.ModifyDate = DateTime.Now;
            if (existingSubscription == null)
            {
                // Create new subscription
                var newSubscription = new SmartqSubscription
                {
                    ClientId = mealSubscription.ClientId,
                    StartDate = mealSubscription.StartDate,
                    EndDate = mealSubscription.EndDate
                };
                await _context.SmartqSubscriptions.AddAsync(newSubscription, ct);
<<<<<<< HEAD

=======
                
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                await _context.SaveChangesAsync(ct);
            }
            else
            {
                // Update existing subscription
                existingSubscription.StartDate = mealSubscription.StartDate;
                existingSubscription.EndDate = mealSubscription.EndDate;
                _context.SmartqSubscriptions.Update(existingSubscription);
                await _context.SaveChangesAsync(ct);
                if (mealSubscription.ExitReasonId > 0)
                {
<<<<<<< HEAD

                    if (mowClient != null)
                    {
=======
                    
                    if (mowClient != null) 
                    { 
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                        mowClient.ExitResaonId = mealSubscription.ExitReasonId;
                        mowClient.ExitDate = mealSubscription.EndDate?.Date.Add(DateTime.Now.TimeOfDay);
                        _context.MowClients.Update(mowClient);
                        await _context.SaveChangesAsync(ct);
<<<<<<< HEAD
                    }
=======
                    } 
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                }
                else
                {
                    if (mowClient != null)
                    {
                        mowClient.ExitResaonId = null;
                        mowClient.ExitDate = null;
                        _context.MowClients.Update(mowClient);
                        await _context.SaveChangesAsync(ct);
                    }
                }
                await _context.SaveChangesAsync(ct);
            }
        }
        public async Task<ClientMealDetailsDto> GetMealDetailsByClientId(RequestIdDto clientId, CancellationToken ct)
        {
            // Execute queries sequentially with AsNoTracking
            var subscription = await _context.SmartqSubscriptions
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.ClientId == clientId.Id, ct);

            var subscriptionItems = await _context.SmartqSubscriptionItems
                .AsNoTracking()
                .Where(si => si.ClientId == clientId.Id)
                .ToListAsync(ct);

            // Map subscription items to DTOs
            var subscriptionItemsDto = MapToMealSubscriptionItemDtos(subscriptionItems);

            // Map subscription to DTO
            var subscriptionDto = MapToMealSubscriptionDto(subscription);

            // Return the result
            return new ClientMealDetailsDto
            {
                MealSubscription = subscriptionDto,
                MealSubscriptionItems = subscriptionItemsDto
            };
        }

        private List<MealSubscriptionItemDto> MapToMealSubscriptionItemDtos(List<SmartqSubscriptionItem> subscriptionItems)
        {
            return subscriptionItems.Select(si => new MealSubscriptionItemDto
            {
                ClientId = si.ClientId,
                MealCategory = si.MealCategory,
                MealTypeId = si.MealTypeId,
                SpecialInstructionIds = si.SpecialInstructionIds,
                Details = si.Details,
                Monday = si.Monday,
                Tuesday = si.Tuesday,
                Wednesday = si.Wednesday,
                Thursday = si.Thursday,
                Friday = si.Friday,
                Saturday = si.Saturday,
                Sunday = si.Sunday,
                CustomId = si.CustomId
            }).ToList();
        }

        private MealSubscriptionDto? MapToMealSubscriptionDto(SmartqSubscription? subscription)
        {
            if (subscription == null)
            {
                return null;
            }
<<<<<<< HEAD
            var clientData = _context.MowClients.FirstOrDefaultAsync(d => d.UserId == subscription.ClientId);

=======
            var clientData =  _context.MowClients.FirstOrDefaultAsync(d => d.UserId == subscription.ClientId);
             
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            return new MealSubscriptionDto
            {
                ClientId = subscription.ClientId,
                StartDate = subscription.StartDate,
                EndDate = subscription.EndDate,
<<<<<<< HEAD
                ExitReasonId = clientData!.Result!.ExitResaonId ?? 0
=======
                ExitReasonId = clientData!.Result!.ExitResaonId??0
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            };
        }

        public async Task<bool> AddFeedback(MealHistorySmartqFeedbackDto feedback, CancellationToken ct)
        {
            try
            {
                var model = await _context.SmartqFeedbacks.FirstOrDefaultAsync(d => d.OrderId == feedback.OrderId, ct);
                if (model == null)
                {
                    model = new SmartqFeedback
                    {
                        OrderId = feedback.OrderId,
                        FeedbackDetails = feedback.FeedbackDetails,
                        FeedbackType = feedback.FeedbackType,
                        CustomType = feedback.CustomType,
                        UpdatedBy = feedback.UpdatedBy,
                        UpdatedOn = feedback.UpdatedOn,
                        ClientId = feedback.ClientId
                    };
                    await _context.SmartqFeedbacks.AddAsync(model, ct); // create
                }
                else
<<<<<<< HEAD
                {
=======
        {
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                    model.FeedbackDetails = feedback.FeedbackDetails;
                    model.FeedbackType = feedback.FeedbackType;
                    model.CustomType = feedback.CustomType;
                    model.UpdatedBy = feedback.UpdatedBy;
                    model.UpdatedOn = feedback.UpdatedOn;
                    _context.SmartqFeedbacks.Update(model); // update
                }
                var client = _context.MowClients.FirstOrDefault(d => d.UserId == feedback.ClientId);
                if (client != null)
                {
                    client!.ModifyDate = DateTime.Now;
                    _context.MowClients.Update(client);
                }

                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch (Exception ex)
<<<<<<< HEAD
            {
=======
                {
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                Console.WriteLine(ex);
                return false;
            }
        }


        public async Task<(IList<MealHistoryResponseDto>, PaginationInformation pageInfo)> GetMealHistoryRecordsByClientId(
            PaginationRequest paginationRequestDto,
            string searchDto,
            bool isActive,
            string? search,
            string? startDate,
            string? endDate,
            long createdBy,
            CancellationToken ct)
        {
            try
            {
                DateTime? parsedStartDate = null;
                DateTime? parsedEndDate = null;

                // Parse start and end dates
                if (!string.IsNullOrEmpty(startDate))
                {
                    parsedStartDate = DateTime.Parse(startDate);
                }
                if (!string.IsNullOrEmpty(endDate))
                {
                    parsedEndDate = DateTime.Parse(endDate);
                }

                // Build the query
                var query = BuildTemplateSearchQuery(search, searchDto, parsedStartDate, parsedEndDate, createdBy, isActive);

                // Fetch total count of records
                var totalCount = await query.CountAsync();
                // Create pagination information
                var paginationInformation = new PaginationInformation(totalCount, paginationRequestDto.PageNo, paginationRequestDto.PageSize);

                // Apply pagination
                query = PaginationHelper.ApplyPagination(query, paginationRequestDto);

                // Fetch paginated items
                var items = await query.ToListAsync(ct);

                return (items, paginationInformation);
            }
            catch (Exception ex)
            {
                // Log the exception (you can replace this with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw; // Re-throw the exception to ensure it propagates
            }
        }


        private IQueryable<MealHistoryResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, DateTime? startDate, DateTime? endDate, long createdById, bool showRecordsFeedBackWith)
        {

            var query = BuildBaseQuery(createdById);
            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(s => string.Compare(s.OrderDate, startDate.Value.ToString("yyyy-MM-dd")) >= 0 &&
                                         string.Compare(s.OrderDate, endDate.Value.ToString("yyyy-MM-dd")) <= 0);
<<<<<<< HEAD
            }
            else if (startDate.HasValue)
=======
            }else if (startDate.HasValue)
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            {
                query = query.Where(s => string.Compare(s.OrderDate, startDate.Value.ToString("yyyy-MM-dd")) >= 0);
            }
            else if (endDate.HasValue)
            {
                query = query.Where(s => string.Compare(s.OrderDate, endDate.Value.ToString("yyyy-MM-dd")) <= 0);
            }
            if (showRecordsFeedBackWith)
            {
                query = query.Where(u => u.FeedbackType != null);

            }
            return query;
        }
        private IQueryable<MealHistoryResponseDto> BuildBaseQuery(long createdById)
        {
            return from s in _context.SmartqOrderItems
                   join m in _context.MowMealTypes on s.MealTypeId equals m.MealId into mealJoin
                   from m in mealJoin.DefaultIfEmpty()
                   join f in _context.SmartqFeedbacks on s.OrderId equals f.OrderId into feedbackJoin
                   from f in feedbackJoin.DefaultIfEmpty()
                   join su in _context.AdministrationAccounts on f.UpdatedBy equals su.Id into feedbackUser
                   from su in feedbackUser.DefaultIfEmpty()
<<<<<<< HEAD
                   join mc in _context.MowMealCredits on s.OrderId equals mc.OrderId into mealCreditJoin
                   from mc in mealCreditJoin.DefaultIfEmpty()
                   join mcu in _context.AdministrationAccounts on mc.CreatedBy equals mcu.Id into mealCreditUser
                   from mcu in mealCreditUser.DefaultIfEmpty()
                   where s.ClientId == createdById
                   group new { s, m, f, su, mc, mcu } by s.OrderDate into g
                   orderby g.Key descending
                   select new MealHistoryResponseDto
                   {
                       OrderDate = g.Key,
                       OrderId = g.Select(x => x.s.OrderId).FirstOrDefault(),
                       OrderDate2 = g.Select(x => DateTime.ParseExact(x.s.OrderDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture)).FirstOrDefault(),
=======
                   where s.ClientId == createdById
                   group new { s, m, f ,su } by s.OrderDate into g
                   orderby g.Key descending
                   select new MealHistoryResponseDto
                   {  
                       OrderDate = g.Key,
                       OrderId = g.Select(x => x.s.OrderId).FirstOrDefault(), 
                       OrderDate2= g.Select(x=>DateTime.ParseExact(x.s.OrderDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture)).FirstOrDefault(),
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                       ClientId = createdById,
                       FeedbackDetails = g.Max(x => x.f.FeedbackDetails),
                       FeedbackType = g.Max(x => x.f.FeedbackType),
                       FeedBackUpdateDate = g.Max(x => x.f.UpdatedOn),
                       CustomType = g.Max(x => x.f.CustomType),
                       FeedbackBy = g.Max(x => x.su.FullName),
                       UpdatedOn = g.Max(x => x.f.UpdatedOn),
                       MN_Qty = g.Max(x => x.s.MealCategory == "MN" ? x.s.Quantity : (int?)null),
                       FMN_Qty = g.Max(x => x.s.MealCategory == "FMN" ? x.s.Quantity : (int?)null),
                       DS_Qty = g.Max(x => x.s.MealCategory == "DS" ? x.s.Quantity : (int?)null),
                       FDS_Qty = g.Max(x => x.s.MealCategory == "FDS" ? x.s.Quantity : (int?)null),
                       MN_MealName = g.Max(x => x.s.MealCategory == "MN" ? x.m.MealName : null),
                       FMN_MealName = g.Max(x => x.s.MealCategory == "FMN" ? x.m.MealName : null),
                       DS_MealName = g.Max(x => x.s.MealCategory == "DS" ? x.m.MealName : null),
                       FDS_MealName = g.Max(x => x.s.MealCategory == "FDS" ? x.m.MealName : null),
                       MN_MealTypeId = g.Max(x => x.s.MealCategory == "MN" ? x.s.MealTypeId : (long?)null),
                       FMN_MealTypeId = g.Max(x => x.s.MealCategory == "FMN" ? x.s.MealTypeId : (long?)null),
                       DS_MealTypeId = g.Max(x => x.s.MealCategory == "DS" ? x.s.MealTypeId : (long?)null),
<<<<<<< HEAD
                       FDS_MealTypeId = g.Max(x => x.s.MealCategory == "FDS" ? x.s.MealTypeId : (long?)null),
                       CreditMealRemarkDetails = g.Max(x => x.mc.Remarks),
                       CreditMealBy = g.Max(x => x.mcu.FullName),
                       CreditMealCreatedOn = g.Max(x => x.mc.CreatedDate),

=======
                       FDS_MealTypeId = g.Max(x => x.s.MealCategory == "FDS" ? x.s.MealTypeId : (long?)null)
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                   };
        }

        public async Task<bool> DeleteFeedback(RequestOrderIdDto deleteOrder, CancellationToken ct)
        {
            try
            {
                var feedback = await _context.SmartqFeedbacks.FirstOrDefaultAsync(f => f.OrderId == deleteOrder.OrderId, ct);
                if (feedback == null)
                {
                    return false;
                }
                var client = _context.MowClients.FirstOrDefault(d => d.UserId == feedback.ClientId);
                if (client != null)
                {
                    client!.ModifyDate = DateTime.Now;
                    _context.MowClients.Update(client);
                }

                _context.SmartqFeedbacks.Remove(feedback);
                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }


        public async Task<ClientDetailsResponseDto> GetById(RequestIdDto dto, CancellationToken ct)
        {
            var client = await _context.MowClients
                .Where(c => c.Id == dto.Id)
                .Select(c => new ClientDetailsResponseDto
                {
                    Id = c.Id,
                    FirstName = c.FirstName,
                    LastName = c.LastName,
                    Title = c.Title,
                    Address1 = c.Address1,
                    SystemOwner = c.SystemOwner,
                    Address2 = c.Address2,
                    Suburb = c.Suburb,
                    PhoneNumber = c.PhoneNumber,
                    Accident = c.Accident,
                    SequenceNo = c.SequenceNo,
                    EmailId = c.EmailId,
                    DeliveryInstruction = c.DeliveryInstruction,
                    EmergencyNumber = c.EmergencyNumber,
                    OracleId = c.OracleId,
                    Zipcode = c.Zipcode,
                    NhiNo = c.NhiNo,
                    HearingDetails = c.HearingDetails,
                    AccountAddress = c.AccountAddress,
                    AccountContact = c.AccountContact,
                    AccountEmail = c.AccountEmail,
                    ReferralDate = c.ReferralDate,
                    MobilityDetails = c.MobilityDetails,
                    SightDetails = c.SightDetails,
                    ACCDate = c.ACCDate,
                    ACCToDate = c.ACCToDate,
                    ACCQuotenumber = c.ACCQuotenumber,

                    IdOld = c.IdOld,
                    Dob = c.Dob,
                    Gender = c.Gender,
                    Route = _context.MowClientRoutes
                        .Where(cc => cc.MowClientId == c.Id)
                        .Join(_context.MowRoutes, cc => cc.MowRoutesId, route => route.Id, (cc, route) => route.RouteName)
                        .FirstOrDefault(),
                    CityName = _context.MowClientCities
                        .Where(cc => cc.MowClientId == c.Id)
                        .Join(_context.MowCities, cc => cc.MowCityId, city => city.Id, (cc, city) => city.Name)
                        .FirstOrDefault(),
                    MowCityId = _context.MowClientCities
                        .Where(cc => cc.MowClientId == c.Id)
                        .Select(cc => cc.MowCityId)
                        .FirstOrDefault(),
                    MowRoutesId = _context.MowClientRoutes
                        .Where(cc => cc.MowClientId == c.Id)
                        .Select(cc => cc.MowRoutesId)
                        .FirstOrDefault(),
                    MowKitchenId = _context.MowClientKitchens
                        .Where(cc => cc.MowClientId == c.Id)
                        .Select(cc => cc.MowKitchenId)
                        .FirstOrDefault(),
                    MowEthnicityId = _context.MowClientEthnicity
                        .Where(cc => cc.MowClientId == c.Id)
                        .Select(cc => cc.MowEthnicityId)
                        .FirstOrDefault(),
                    MowDhbId = _context.MowClientDhbs
                        .Where(cc => cc.MowClientId == c.Id)
                        .Select(cc => cc.MowDhbId)
                        .FirstOrDefault(),
                    UserId = c.UserId,
                    MowRefferalId = _context.MowClientReferralSources
                        .Where(cc => cc.MowClientId == c.Id)
                        .Join(_context.MowReferralSources, cc => cc.MowReferralSourceId, referral => referral.Id, (cc, referral) => referral.Id)
                        .FirstOrDefault(),
                    SapId = c.SapId,
                    EmergencyName = c.EmergencyContactName,
                    EmergencyContactRelationship = c.EmergencyRelationship

                })
                .FirstOrDefaultAsync(ct);

            return client ?? new ClientDetailsResponseDto();
        }



        public async Task<List<MealInfoDto>> GetMealInfo(MealInfoRequestDto request, CancellationToken ct)
        {
            try
            {
                var today = DateTime.Today.DayOfWeek.ToString();

                // Step 1: Fetch SmartqSubscriptions instead of SmartqOrderItems
                var subscriptionItems = await _context.SmartqSubscriptionItems
                    .Where(x => x.ClientId == request.ClientId && x.SpecialInstructionIds != null)
                    .ToListAsync(ct);

                // Step 2: Perform in-memory splitting
                var splitItems = new List<SplitItemDto>();
                foreach (var item in subscriptionItems)
                {
                    if (!string.IsNullOrWhiteSpace(item.SpecialInstructionIds))
                        SplitSpecialInstructions(item, splitItems);
                    else
                    {
                        // Still add item if MealTypeId is valid, even if no special instructions
                        splitItems.Add(new SplitItemDto
                        {
                            SplitValue = "0",
                            MealCategory = item.MealCategory!,
                            ClientId = item.ClientId,
                            MealTypeId = item.MealTypeId,
                            Details = item.Details ?? string.Empty,
                            Quantity = GetQuantityForDay(item, today),
<<<<<<< HEAD
                            SpecialInstructionIds = ""
=======
                            SpecialInstructionIds=""
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                        });
                    }
                }

                // Step 3: Perform joins and grouping
                var query = from split in splitItems
                            join inst in _context.MowSpecialInstructions
                                on Convert.ToInt32(split.SplitValue) equals inst.SplInstId into instGroup
<<<<<<< HEAD
                            //  where split.SplitValue!=""
                            from inst in instGroup.DefaultIfEmpty()
                            join mealType in _context.MowMealTypes
                                on split.MealTypeId equals mealType.MealId
                            where mealType.IsSpl == true
=======
                              //  where split.SplitValue!=""
                            from inst in instGroup.DefaultIfEmpty()
                            join mealType in _context.MowMealTypes
                                on split.MealTypeId equals mealType.MealId
                                where mealType.IsSpl == true
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                            join client in _context.MowClients
                                on split.ClientId equals client.UserId
                            join cr in _context.MowClientRoutes
                                on client.Id equals cr.MowClientId
                            join route in _context.MowRoutes
                                on cr.MowRoutesId equals route.Id
                            group new { split, inst, mealType, client, route } by new
                            {
                                client.UserId,
                                mealType.MealCategory,
                                mealType.MealName,
                                mealType.MealId,
                                client.FirstName,
                                client.LastName,
                                route.RouteName,
                                split.Quantity,
                                split.Details
                            } into g
                            let label1 = string.Join(",",
                                g.OrderBy(x => int.TryParse(x.split.SplitValue, out var val) ? val : 0)
                                 .Select(x => x.inst?.SplInstName)
                                 .Where(x => !string.IsNullOrWhiteSpace(x))
                                 .Distinct())
                            let label2 = string.Join(",",
                                g.OrderBy(x => int.TryParse(x.split.SplitValue, out var val) ? val : 0)
                                 .Select(x => x.split.Details)
                                 .Where(x => !string.IsNullOrWhiteSpace(x))
                                 .Distinct())
                            select new MealInfoDto
                            {
                                UserId = g.Key.UserId ?? 0,
                                MealCategory = g.Key.MealCategory,
                                MealName = g.Key.MealName,
                                MealTypeId = g.Key.MealId ?? 0,
                                FirstName = g.Key.LastName + ", " + g.Key.FirstName,
                                RouteName = g.Key.RouteName,
<<<<<<< HEAD
                                Quantity = g.Key.Quantity ?? 0,
=======
                                Quantity = g.Key.Quantity??0,
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                                SpecialInstructions = CombineLabels(label1, label2),
                                OtherDetails = g.Key.Details
                            };

                return query.ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<MealInfoDto>();
            }
        }
        public void SplitSpecialInstructions(SmartqSubscriptionItem item, List<SplitItemDto> result)
        {
            if (string.IsNullOrEmpty(item.SpecialInstructionIds)) return;

            var parts = item.SpecialInstructionIds.Split(',');
            for (int i = 0; i < parts.Length; i++)
            {
                result.Add(new SplitItemDto
                {
                    SplitValue = parts[i],
                    MealCategory = item.MealCategory!,
                    ClientId = item.ClientId,
                    MealTypeId = item.MealTypeId,
                    Details = item.Details!,
                    Quantity = GetQuantityForDay(item, DateTime.Today.DayOfWeek.ToString())
                });
            }
        }

        private static string CombineLabels(string label1, string label2)
        {
            if (!string.IsNullOrWhiteSpace(label1) && !string.IsNullOrWhiteSpace(label2))
                return $"{label1},{label2}";
            if (!string.IsNullOrWhiteSpace(label1))
                return label1;
            if (!string.IsNullOrWhiteSpace(label2))
                return label2;
            return null;
        }
        private static int GetQuantityForDay(SmartqSubscriptionItem sub, string day)
        {
            var property = typeof(SmartqSubscriptionItem).GetProperty(day, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (property != null && property.PropertyType == typeof(int?))
            {
                var value = (int?)property.GetValue(sub);
                return value ?? 0;
            }
            return 0;
        }

        public async Task<List<MowKitchen>> GetKitchenByDhbId(long dhbId, CancellationToken ct)
        {
            var kitchens = await (from rk in _context.MowDhbKitchens
                                  join k in _context.MowKitchens on rk.MowKitchenId equals k.Id
                                  where rk.MowDhbId == dhbId
                                     && k.Status == "Active"
                                  select new MowKitchen
                                  {
                                      Id = k.Id,
                                      KitName = k.KitName,
<<<<<<< HEAD
                                      CutoffTime = k.CutoffTime,
                                      CostCenter=k.CostCenter
=======
                                      CutoffTime = k.CutoffTime
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                                  }).ToListAsync(ct);

            return kitchens;
        }


        public async Task<List<MowRoute>> GetRoutesByKitchenId(long kitchenId, CancellationToken ct)
        {
            var routes = await (from rk in _context.MowRoutesKitchens
                                join r in _context.MowRoutes on rk.MowRoutesId equals r.Id
                                where rk.MowKitchenId == kitchenId
<<<<<<< HEAD
                                      && r.Status == "Active"
=======
                                      && r.Status == "Active" 
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                                select new MowRoute
                                {
                                    Id = r.Id,
                                    RouteName = r.RouteName
                                }).ToListAsync(ct);

            return routes;
        }


        public async Task<List<MowClient>> GetClientsByRouteId(long routeId, CancellationToken ct)
        {
<<<<<<< HEAD
            var clients = await (from client in
=======
            var clients = await (from client in 
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
                                     _context.MowClients
                                 join clientRoute in _context.MowClientRoutes on client.Id equals clientRoute.MowClientId
                                 where clientRoute.MowRoutesId == routeId
                                 select client).ToListAsync(ct);

            return clients;
        }

        public async Task<List<EmergencyRelationshipDto>> GetEmergencyRelationship(CancellationToken ct)
        {
            var results = await (from emergency in _context.EmergencyRelationships
                                 select new EmergencyRelationshipDto
                                 {
                                     Id = emergency.Id,
                                     RelationshipName = emergency.RelationshipName
                                 }
                                 ).ToListAsync(ct);
            return results;
        }

<<<<<<< HEAD
        public async Task<bool> AddCreditMealAsync(MealHistoryCreditMealDto request, CancellationToken ct)
        {
            try
            {
                var model = await _context.MowMealCredits.FirstOrDefaultAsync(d => d.OrderId == request.OrderId, ct);
                if (model == null)
                {
                    model = new MowMealCredit
                    {
                        OrderId = request.OrderId,
                        Remarks = request.CreditMealRemarkDetails,
                        IsCreditFlag = request.IsCreditFlag,
                        MealCreditCount = request.MealCreditCount,
                        CreditedDate = request.CreditedDate,
                        ClientId = request.ClientId,
                        CreatedBy = request.CreatedBy,
                        CreatedDate = request.CreatedOn
                    };
                    await _context.MowMealCredits.AddAsync(model, ct); // create
                }
                else
                {
                    model.Remarks = request.CreditMealRemarkDetails;
                    model.IsCreditFlag = request.IsCreditFlag;
                    model.MealCreditCount = request.MealCreditCount;
                    model.CreditedDate = request.CreditedDate;
                    model.ModifiedBy = request.CreatedBy;
                    model.ModifiedDate = request.CreatedOn;
                    _context.MowMealCredits.Update(model); // update
                }
                var client = _context.MowClients.FirstOrDefault(d => d.UserId == request.ClientId);
                if (client != null)
                {
                    client!.ModifyDate = DateTime.Now;
                    _context.MowClients.Update(client);
                }

                await _context.SaveChangesAsync(ct);
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }
=======
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
    }
}
