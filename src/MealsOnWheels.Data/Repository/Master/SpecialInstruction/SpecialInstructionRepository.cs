using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master.SpecialInstruction;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Data.RequestEnum.RequestEnum;

namespace MealsOnWheels.Data.Repository.Master.SpecialInstruction
{
 

    public class SpecialInstructionRepository : MowRepository<MowSpecialInstruction>, ISpecialInstructionRepository
    {
        private readonly MowContext context;

        public SpecialInstructionRepository(MowContext dbContext) : base(dbContext)
        {
            context = dbContext;
        }
        public async Task<long> CreateOrUpdateSpecialInstruction(SpecialInstructionRequestDto data, CancellationToken ct)
        {
            try
            {
                // Step 1: Check for duplicate SplInstName
                if (await IsDuplicateSplInstName(data.SplInstName, data.Id, ct))
                {
                    return -1; // Indicate duplicate SplInstName
                }

                // Step 2: Retrieve existing entity or create a new one
                var model = await GetOrCreateSpecialInstructionEntity(data.Id, ct);

                // Step 3: Update entity properties
                UpdateSpecialInstructionProperties(model, data);

                if (model.Id == 0)
                {
                    // Step 4: Create new SpecialInstruction
                    model.CreatedDate = DateTime.Now;
                    model.Status = StatusType.ActiveStatus.GetDescription();
                    await Add(model, ct);

                    // Step 5: Add MealTypeSpecialInstruction if MealTypeId is provided
                    if (data.MealTypeId != null && data.MealTypeId.Any())
                    {
                        await AddMealTypeSpecialInstructions(model.Id, data.MealTypeId, ct);
                    }
                }
                else
                {
                    // Step 6: Update existing SpecialInstruction
                    await Update(model, ct);

                    // Step 7: Update MealTypeSpecialInstruction if it exists
                    if (data.MealTypeId != null && data.MealTypeId.Any())
                    {
                        await UpdateMealTypeSpecialInstructions(model.Id, data.MealTypeId, ct);
                    }
                }

                // Step 8: Save changes to the database
                await context.SaveChangesAsync(ct);
                return model.Id;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return 0; // Indicate failure
            }
        }
        private async Task AddMealTypeSpecialInstructions(long specialInstructionId, List<long> mealTypeIds, CancellationToken ct)
        {
            var mealTypeSpecialInstructions = mealTypeIds.Select(mealTypeId => new MowMealTypeSpecialInstruction
            {
                MowSpecialInstructionsId = specialInstructionId,
                MowMealTypeId = mealTypeId
            }).ToList();

            await context.MowMealTypeSpecialInstructions.AddRangeAsync(mealTypeSpecialInstructions, ct);
        }
        private async Task UpdateMealTypeSpecialInstructions(long specialInstructionId, List<long> mealTypeIds, CancellationToken ct)
{
    // Remove existing MealTypeSpecialInstructions for the given specialInstructionId
    var existingInstructions = context.MowMealTypeSpecialInstructions
        .Where(m => m.MowSpecialInstructionsId == specialInstructionId);

    context.MowMealTypeSpecialInstructions.RemoveRange(existingInstructions);

    // Add new MealTypeSpecialInstructions
    await AddMealTypeSpecialInstructions(specialInstructionId, mealTypeIds, ct);
}

        // Helper method to check for duplicate SplInstName
        private async Task<bool> IsDuplicateSplInstName(string? splInstName, long id, CancellationToken ct)
        {
            return await context.MowSpecialInstructions
                .AnyAsync(d => d.SplInstName == splInstName && d.Id != id, ct);
        }

        // Helper method to retrieve or create a new SpecialInstruction entity
        private async Task<MowSpecialInstruction> GetOrCreateSpecialInstructionEntity(long id, CancellationToken ct)
        {
            return await context.MowSpecialInstructions
                .FirstOrDefaultAsync(d => d.Id == id, ct) ?? new MowSpecialInstruction();
        }

        // Helper method to update SpecialInstruction properties
        private void UpdateSpecialInstructionProperties(MowSpecialInstruction model, SpecialInstructionRequestDto data)
        {
            model.SplInstName = data.SplInstName;
            model.Status = data.Status;
            model.SystemOwner = data.SystemOwner;
            model.SystemChangedby = data.SystemOwner;
            model.ChangedDate = DateTime.Now;
        }

        public async Task<SpecialInstructionResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
                var applicationModel = await context.MowSpecialInstructions
                   .Where(app => app.Id == data.Id)
                   .Select(result => new SpecialInstructionResponseDto
                   {
                       Id = result.Id,
                       ChangedDate = result.ChangedDate,
                       CreatedDate = result.CreatedDate,
                       SplInstId = result.SplInstId,
                       SplInstName = result.SplInstName!,
                       Status = result.Status!,
                       SystemChangedBy = result.SystemChangedby,
                       SystemOwner = result.SystemOwner,
                       MealId = context.MowMealTypeSpecialInstructions
                        .Where(dc => dc.MowSpecialInstructionsId == result.Id)
                        .Select(dc => dc.MowMealTypeId) // Get the MealTypeId directly
                        .ToList() // Convert to a list

                   })
                   .FirstOrDefaultAsync(ct);

            return applicationModel ?? new SpecialInstructionResponseDto();
        }

        public async Task DeactivateSpecialInstruction(long id, CancellationToken ct)
        {
            var specialInstruction = await context.MowSpecialInstructions.FindAsync(new object[] { id }, ct);
            if (specialInstruction != null)
            {
                specialInstruction.Status = StatusType.InActiveStatus.GetDescription();
                context.MowSpecialInstructions.Update(specialInstruction);
                await context.SaveChangesAsync(ct);
            }
        }



        public async Task<(IList<SpecialInstructionResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.SplInstName);
            var totalCount = await query.CountAsync(ct);
            var paginationInformation = new PaginationInformation(totalCount, paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);
        }
        private IQueryable<SpecialInstructionResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowSpecialInstructions
                        orderby app.SplInstName ascending
                        select new SpecialInstructionResponseDto
                        {
                            Id = app.Id,
                            ChangedDate = app.ChangedDate,
                            CreatedDate = app.CreatedDate,
                            SplInstId = app.SplInstId,
                            SplInstName = app.SplInstName!,
                            Status = app.Status!,
                            SystemChangedBy = app.SystemChangedby,  
                            SystemOwner = app.SystemOwner   

                        };
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.SplInstName!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.SplInstName!.Contains(searchDto.Trim()));
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }



        public async Task<List<MowSpecialInstruction>> GetAllSpecialInstructionByStatus(string isActive, CancellationToken ct)
        {
            return await context.MowSpecialInstructions.Where(r => r.Status == isActive).ToListAsync(ct);
        }

        public async Task<SpecialInstructionsByMealCategoryDto> GetSpecialInstructionsMealTypeWiseAsync(CancellationToken ct)
        {
            // Fetch data from the database
            var specialInstructions = await (from mt in context.MowMealTypes
                                             join mts in context.MowMealTypeSpecialInstructions on mt.Id equals mts.MowMealTypeId
                                             join msi in context.MowSpecialInstructions on mts.MowSpecialInstructionsId equals msi.Id
                                             where msi.Status == "Active" // Optional: Filter by active status
                                             select new
                                             {
                                                 MealCategory = mt.MealCategory,
                                                 SplInstId = msi.SplInstId, // Use spl_inst_id
                                                 SpecialInstructionName = msi.SplInstName,
                                                 Status = msi.Status
                                             }).ToListAsync(ct); // Fetch data into memory

            // Initialize the response model
            var result = new SpecialInstructionsByMealCategoryDto();

            // Group and populate the model
            var groupedData = specialInstructions
                .GroupBy(x => x.MealCategory)
                .ToDictionary(
                    g => g.Key,
                    g => g
                        .GroupBy(x => x.SpecialInstructionName) // Ensure unique names within each category
                        .Select(x => x.First()) // Take the first record for each unique name
                        .Select(x => new SpecialInstructionDto
                        {
                            SplInstId = x.SplInstId ?? 0, // Map spl_inst_id
                            SpecialInstructionName = x.SpecialInstructionName,
                            Status = x.Status
                        })
                        .ToList()
                );

            // Map grouped data to the model
            if (groupedData.ContainsKey("MN")) result.MN = groupedData["MN"];
            if (groupedData.ContainsKey("FDS")) result.FDS = groupedData["FDS"];
            if (groupedData.ContainsKey("FMN")) result.FMN = groupedData["FMN"];
            if (groupedData.ContainsKey("DS")) result.DS = groupedData["DS"];

            return result;
        }


        public async Task<long> GetMaxSpecialInstructionIdAsync(CancellationToken ct)
        {
            try
            {
                // Fetch the maximum Spl_Inst_Id value, ensuring null values are ignored
                var maxSpecialInstructionId = await context.MowSpecialInstructions
                    .Where(r => r.SplInstId.HasValue) // Ensure Spl_Inst_Id is not null  
                    .MaxAsync(r => r.SplInstId!.Value, ct); // Use MaxAsync with a selector to get the maximum value  

                return maxSpecialInstructionId;
            } catch (InvalidOperationException)
            {
                // Handle the case where there are no records in the table  
                return 0;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred while retrieving the maximum Spl_Inst_Id: {ex.Message}");
                throw;
            }
        }
    }
}
