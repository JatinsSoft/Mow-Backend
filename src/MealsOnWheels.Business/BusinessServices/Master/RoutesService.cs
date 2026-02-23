using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master
{
   
    public class RoutesService(IRoutesRepository routesRepository, IMapper mapper) : IRoutesService
    {

        public async Task<ServiceOperationResult<long>> CreateOrUpdateRoute(RoutesDto entity, CancellationToken ct)
        {
            var result = await routesRepository.CreateOrUpdateRoute(mapper.Map<RoutesDto>(entity), ct);
            
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.RouteExist.GetDescription() : string.Empty);

            return data;
        }
        public async Task<ServiceOperationResult<bool>> DeleteRoute(RequestIdDto entity, CancellationToken ct)
        {

            MowRoute obj = (await routesRepository.GetFirstOrDefault(x => x.Id == entity.Id, ct));
            if (obj != null)
            {
                routesRepository.Remove(obj);
                return ServiceOperationResult.CreateWithSuccess(true, string.Empty);
            }
            return ServiceOperationResult.CreateWithSuccess(false, string.Empty);
        }
        public async Task<ServiceOperationResult<List<RoutesResponseDto>>> GetDataAsync(CancellationToken ct)
        {
            var routeData = await routesRepository.GetAll(ct);
            if (routeData != null)
            {
                var activeRoutes = routeData
                    .Where(r => r.Status== StatusType.ActiveStatus.GetDescription())
                    .OrderBy(r => r.RouteName) 
                    .ToList();

                if (activeRoutes.Any())
                {
                    return ServiceOperationResult.CreateWithSuccess(
                        mapper.Map<List<RoutesResponseDto>>(activeRoutes),
                        string.Empty
                    );
                }
            }

            return ServiceOperationResult.CreateWithFailure<List<RoutesResponseDto>>(
                ResponseMessagesList.NoRecordFound.GetDescription()
            );
        }

        public async Task<ServiceOperationPaginatedResult<IList<RoutesResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await routesRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<RoutesResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }


        public async Task<ServiceOperationResult<RoutesResponseDto>> RouteDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var routeData = await routesRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(routeData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<RoutesResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }


        public async Task<ServiceOperationResult<bool>> DeactivateRoute(long id, CancellationToken ct)
        {
            bool data = await routesRepository.DeactivateRoute(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }
    }
}

