using AutoMapper;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Business.IBusinessServices.Master;
namespace MealsOnWheels.Business.BusinessServices.Master
{
    public class KitchenDetailsService(IKitchenDetailsRepository kitchenDetailsRepository, IMapper mapper) : IKitchenDetailsService
    {
        public async Task<ServiceOperationResult<List<KitchenDataDto>>> GetAllKitchenDetails(CancellationToken ct)
        {
            var kitchenData = await kitchenDetailsRepository.GetAll(ct);
            var activeSortedKitchens = kitchenData?.Where(k => k.Status == StatusType.ActiveStatus.GetDescription()).OrderBy(k => k.KitName).ToList();
            if (activeSortedKitchens != null && activeSortedKitchens.Count > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<KitchenDataDto>>(activeSortedKitchens), string.Empty);
            }

            return ServiceOperationResult.CreateWithFailure<List<KitchenDataDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<List<KitchenDataDto>>> GetAllKitchenDetailClient(CancellationToken ct)
        {
            var activeSortedKitchens = (await kitchenDetailsRepository.GetAll(ct))
                                  .Where(k =>
                                  k.Status == StatusType.ActiveStatus.GetDescription() &&
                                  !string.IsNullOrWhiteSpace(k.KitName) &&
                                  !k.KitName.Trim().Equals("All", StringComparison.OrdinalIgnoreCase)
                                      ).OrderBy(k => k.KitName).ToList();
            if (activeSortedKitchens != null && activeSortedKitchens.Count > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<KitchenDataDto>>(activeSortedKitchens), string.Empty);
            }

            return ServiceOperationResult.CreateWithFailure<List<KitchenDataDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<List<KitchenDataDto>>> GetAllKitchenDetailsforReport(CancellationToken ct)
        {
            var kitchenData = await kitchenDetailsRepository.GetAll(ct);
            if (kitchenData != null && kitchenData.Count > 0)
            {
                var filteredKitchens = kitchenData
                    .Where(k => !string.IsNullOrWhiteSpace(k.KitName) && !k.KitName.Trim().Equals("All", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (filteredKitchens.Any())
                {
                    var sortedKitchens = filteredKitchens.OrderBy(k => k.KitName).ToList();
                    return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<KitchenDataDto>>(sortedKitchens), string.Empty);
                }
            }

            return ServiceOperationResult.CreateWithFailure<List<KitchenDataDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<KitchenDataDto>> GetKitchenDetailsById(long id, CancellationToken ct)
        {
            var individualKitchenData = await kitchenDetailsRepository.GetKitchenWiseDetailList(id, ct);
            if (individualKitchenData != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<KitchenDataDto>(individualKitchenData), string.Empty);
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<KitchenDataDto>(ResponseMessagesList.NoRecordFound.GetDescription());
            }
        }
        public async Task<ServiceOperationResult<int>> SaveKitchenDetails(KitchenDataDto? kitchenDataDto, CancellationToken ct)
        {
            var result = await kitchenDetailsRepository.SaveNewKitchen(mapper.Map<MowKitchen>(kitchenDataDto), ct);
            if (result > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(result, ResponseMessagesList.RemarkAdded.GetDescription());
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<int>(ResponseMessagesList.RemarkFailed.GetDescription());
            }
        }
        public async Task<ServiceOperationResult<int>> UpdateKitchenDetails(KitchenDataDto? kitchenDataDto, CancellationToken ct)
        {
            var result = await kitchenDetailsRepository.UpdateKitchenDetailsList(mapper.Map<MowKitchen>(kitchenDataDto), ct);
            var refinedResult = await kitchenDetailsRepository.UpdateCityAndDhbData(mapper.Map<MowKitchen>(kitchenDataDto), ct);
            if (result > 0 || refinedResult > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(result, ResponseMessagesList.RemarkAdded.GetDescription());
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<int>(ResponseMessagesList.RemarkFailed.GetDescription());
            }
        }
        public async Task<ServiceOperationPaginatedResult<IList<KitchenDataDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto?.PaginationRequestDto??new PaginationRequestDto());
            var (KitchenList, pageInfo) = await kitchenDetailsRepository.GetFilteredData(paginationParams, (paginationRequestDto?.SearchByEntity ?? string.Empty), Isactive, paginationRequestDto?.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<KitchenDataDto>>(KitchenList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<bool>> DeactivateKitchen(long id, CancellationToken ct)
        {
            var result = await kitchenDetailsRepository.DeactivateKitchen(id, ct);
            if (result)
            {
                return ServiceOperationResult.CreateWithSuccess(true, "Kitchen deactivated successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<bool>("Failed to deactivate kitchen.");
        }

        public async Task<ServiceOperationResult<List<KitchenDataDto>>> GetKitchens(CancellationToken ct)
        {
            var kitchenData = await kitchenDetailsRepository.GetAll(ct);
            var activeSortedKitchens = kitchenData?.Where(x=>!string.IsNullOrEmpty(x.KitName)).OrderBy(k => k.KitName).ToList();
            if (activeSortedKitchens != null && activeSortedKitchens.Count > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<KitchenDataDto>>(activeSortedKitchens), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<KitchenDataDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
    }
}
