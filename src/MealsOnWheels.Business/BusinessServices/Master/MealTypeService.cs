using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.PageSetting.MealType;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master
{
    public class MealTypeService(IMealTypeRepository mealTypeRepository, IMapper mapper) : IMealTypeService
    {
        public async Task<ServiceOperationResult<long>> CreateOrUpdateMealType(MealTypeRequestDto entity, CancellationToken ct)
        {
            var result = await mealTypeRepository.CreateOrUpdateMealType(mapper.Map<MealTypeRequestDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.MealTypeExist.GetDescription() : string.Empty);

            return data;
        }
        public async Task<ServiceOperationResult<List<MowMealType>>> GetDataAsync(CancellationToken ct)
        {
            var melaTypeData = await mealTypeRepository.GetAll(ct);
            if (melaTypeData != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<MowMealType>>(melaTypeData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<MowMealType>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationPaginatedResult<IList<MealTypeResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await mealTypeRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<MealTypeResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<MealTypeResponseDto>> MealTypeDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var melaTypeData = await mealTypeRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(melaTypeData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<MealTypeResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<bool>> DeleteMealType(long id, CancellationToken ct)
        {
            bool data = await mealTypeRepository.DeleteMealType(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }

    }
}


