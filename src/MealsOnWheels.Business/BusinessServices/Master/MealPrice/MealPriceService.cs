using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master.MealPrice;
using MealsOnWheels.Data.IRepository.PageSetting.MealPrice;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master.MealPrice
{

    public class MealPriceService(IMealPriceRepository dhbRepository, IMapper mapper) : IMealPriceService
    {

        public async Task<ServiceOperationResult<long>> CreateOrUpdateMealPrice(MealPriceRequestDto entity, CancellationToken ct)
        {
            var result = await dhbRepository.CreateOrUpdateMealPrice(mapper.Map<MealPriceRequestDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.MealPriceExist.GetDescription() : string.Empty);
            return data;
        }

<<<<<<< HEAD
        public async Task<ServiceOperationResult<List<MowMealPriceNew>>> GetDataAsync(CancellationToken ct)
=======
        public async Task<ServiceOperationResult<List<MowMealPrice>>> GetDataAsync(CancellationToken ct)
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        {
            var dhbData = await dhbRepository.GetAll(ct);
            if (dhbData != null)
            {
<<<<<<< HEAD
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<MowMealPriceNew>>(dhbData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<MowMealPriceNew>>(ResponseMessagesList.NoRecordFound.GetDescription());
=======
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<MowMealPrice>>(dhbData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<MowMealPrice>>(ResponseMessagesList.NoRecordFound.GetDescription());
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
        }

        public async Task<ServiceOperationPaginatedResult<IList<MealPriceResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await dhbRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<MealPriceResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<MealPriceResponseDto>> MealPriceDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var dhbData = await dhbRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(dhbData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<MealPriceResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<bool>> DeleteMealPrice(long id, CancellationToken ct)
        {
            bool data = await dhbRepository.DeleteMealPrice(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }

    }
}
