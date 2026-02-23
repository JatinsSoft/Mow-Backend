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
    public class CityService(ICityRepository cityRepository, IMapper mapper) : ICityService
    {
        public async Task<ServiceOperationResult<long>> CreateOrUpdateCity(CityRequestDto entity, CancellationToken ct)
        {
            var result = await cityRepository.CreateOrUpdateCity(mapper.Map<CityRequestDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.CityExist.GetDescription() : string.Empty);

            return data;
        }
        public async Task<ServiceOperationResult<List<MowCity>>> GetDataAsync(CancellationToken ct)
        {
            var cityData = await cityRepository.GetAll(ct);
            var activeSortedCity = cityData?.Where(k => k.Status == StatusType.ActiveStatus.GetDescription()).OrderBy(k => k.Name).ToList();
            if (activeSortedCity != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<MowCity>>(activeSortedCity), string.Empty);

            }
            return ServiceOperationResult.CreateWithFailure<List<MowCity>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationPaginatedResult<IList<CityResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await cityRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<CityResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<CityResponseDto>> CityDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var cityData = await cityRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(cityData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<CityResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<bool>> DeleteCity(long id, CancellationToken ct)
        {
            bool data = await cityRepository.DeleteCity(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }

    }
}


