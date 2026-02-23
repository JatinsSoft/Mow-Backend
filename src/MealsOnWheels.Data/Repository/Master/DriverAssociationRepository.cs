using MealsOnWheels.Data.DataCommonHelper;
using MealsOnWheels.Data.EFContext;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Request;
using Microsoft.EntityFrameworkCore;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Data.Repository.Master
{
  
    public class DriverAssociationRepository : MowRepository<MowDriverAssociation>, IDriverAssociationRepository
    {

        private readonly MowContext context;

        public DriverAssociationRepository(MowContext dbContext) : base(dbContext) => context = dbContext;

        public async Task<long> CreateOrUpdateDriverAssociation(DriverAssociationDto data, CancellationToken ct)
        {

            if (await IsDuplicatedDriverAssociationName(data.Name, data.Id, ct))
            {
                return -1;
            }

            MowDriverAssociation model = new()
            {
                Id = data.Id > 0 ? data.Id : 0,
                Name = data.Name,
                SystemOwner = data.SystemOwner,
                Status = data.Status,
                CreatedDate = DateTime.Now,
                SystemChangedBy = data.SystemChangedBy,
                DeliveryCost =data.DeliveryCost,
                Driver1Name=data.Driver1Name,
                Driver1Email=data.Driver1Email,
                Driver1ContactNo=data.Driver1ContactNo,
                Driver2Name=data.Driver2Name,
                Driver2Email=data.Driver2Email,
                Driver2Cno=data.Driver2Cno,

            };
            if (model.Id == 0)
            {
                model.CreatedDate = DateTime.Now;
                model.Status = StatusType.ActiveStatus.GetDescription();
                await Add(model, ct); 
            }
            else
            {
                await Update(model, ct);
            
            }
            await context.SaveChangesAsync(ct);
            return model.Id;

        }
        private async Task<bool> IsDuplicatedDriverAssociationName(string? driverName, long id, CancellationToken ct)
        {
            return await context.MowDriverAssociations
                .AnyAsync(d => d.Name == driverName && d.Id != id, ct);
        }

        public async Task<(IList<DriverAssociationResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct)
        {
            var query = BuildTemplateSearchQuery(search, searchDto, isActive);
            query = query.OrderBy(v => v.Name);
            var paginationInformation = new PaginationInformation(query.Count(), paginationRequestDto.PageNo, paginationRequestDto.PageSize);
            query = PaginationHelper.ApplyPagination(query, paginationRequestDto);
            var items = await query.ToListAsync(ct);
            return (items, paginationInformation);

        }
        private IQueryable<DriverAssociationResponseDto> BuildTemplateSearchQuery(string? search, string? searchDto, bool isActive)
        {
            var query = from app in context.MowDriverAssociations
                        orderby app.Name ascending
                        select new DriverAssociationResponseDto
                        {
                            Id = app.Id,
                            Name = app.Name,
                            Status = app.Status,
                            SystemOwner = app.SystemOwner!,
                            Driver1ContactNo = app.Driver1ContactNo,
                            Driver1Email=app.Driver1Email,
                            Driver1Name=app.Driver1Name,
                            CreatedDate=app.CreatedDate,
                            DeliveryCost=app.DeliveryCost,
                            DaId=app.DaId,
                            Driver2Cno=app.Driver2Cno,
                            Driver2Email=app.Driver2Email,
                            Driver2Name=app.Driver2Name,
                            SystemChangedBy= app.SystemChangedBy,
                            
                        };
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(u => u.Name!.Contains(search.Trim()));
            }
            if (!string.IsNullOrEmpty(searchDto))
            {
                query = query.Where(u => u.Name!.Contains(searchDto.Trim()));
            }
            if (isActive)
            {
                query = query.Where(u => u.Status!.Equals(StatusType.ActiveStatus.GetDescription()));
            }
            return query;
        }

        public async Task<DriverAssociationResponseDto> GetById(RequestIdDto data, CancellationToken ct)
        {
          

    var applicationModel = await context.MowDriverAssociations
   .Where(app => app.Id == data.Id)
   .Select(app => new DriverAssociationResponseDto
   {
       Id = app.Id,
      DaId=app.DaId,
      DeliveryCost=app.DeliveryCost,
      Driver1ContactNo=app.Driver1ContactNo,
      Driver1Email=app.Driver1Email,
      Driver1Name=app.Driver1Name,
      Driver2Cno=app.Driver2Cno,
      Driver2Email=app.Driver2Email,
      Driver2Name=app.Driver2Name,
      Name=app.Name,
      Status=app.Status,
      CreatedDate = app.CreatedDate,
      SystemOwner = app.SystemOwner,
  
 
   })
   .FirstOrDefaultAsync(ct);
            
            return applicationModel ?? new DriverAssociationResponseDto();
        }

        public async Task<bool> DeactivateDriverAssociation(long id, CancellationToken ct)
        {
            var driver = await context.MowDriverAssociations.FindAsync(new object[] { id }, ct);
            if (driver != null)
            {
                driver.Status = "Inactive";
                context.Update(driver);
                await context.SaveChangesAsync(ct);
                return true;
            }
            else
            {
                return false;
            }
        }


    }
}
