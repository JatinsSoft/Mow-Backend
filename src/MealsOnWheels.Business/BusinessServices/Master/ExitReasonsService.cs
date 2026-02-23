using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MainData;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master
{
    public class ExitReasonsService(IExitReasonsRepository exitReasonsRepository, IMapper mapper) : IExitReasonsService
    {
        public async Task<ServiceOperationResult<List<ExitReasonsDto>>> GetAllExitReasons(CancellationToken ct)
        {
            var exitData = await exitReasonsRepository.GetAll(ct);
            if (exitData != null && exitData.Count > 0)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<ExitReasonsDto>>(exitData), string.Empty);
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<List<ExitReasonsDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
            }
        }
        public async Task<ServiceOperationResult<List<ExitReasonsDto>>> GetExitReasonsById(CustomDataDto? customDataDto, CancellationToken ct)
        {
            var individualReasonData = await exitReasonsRepository.GetReasonWiseDetail(mapper.Map<CustomData>(customDataDto), ct);
            if (individualReasonData != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<ExitReasonsDto>>(individualReasonData), string.Empty);
            }
            else
            {
                return ServiceOperationResult.CreateWithFailure<List<ExitReasonsDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
            }
        }
        public async Task<ServiceOperationResult<int>> SaveExitReasons(ExitReasonsDto exitReasonsDto, CancellationToken ct)
        {
            var existingExitReason = await exitReasonsRepository.GetFirstOrDefault(x => (x.ExitReason ?? string.Empty).Trim().ToLower() == (exitReasonsDto.ExitReason ?? string.Empty).Trim().ToLower(), ct);
            if (existingExitReason.Id == 0)
            {
                var result = await exitReasonsRepository.Add(mapper.Map<MowExitReason>(exitReasonsDto), ct);
                if (result > 0)
                {
                    return ServiceOperationResult.CreateWithSuccess(result, ResponseMessagesList.RemarkAdded.GetDescription());
                }
            }
                return ServiceOperationResult.CreateWithFailure<int>(ResponseMessagesList.RemarkFailed.GetDescription());
        }
        public async Task<ServiceOperationResult<int>> UpdateExitReasons(ExitReasonsDto exitReasonsDto, CancellationToken ct)
        {
            var duplicateExitReason = await exitReasonsRepository.GetFirstOrDefault(x => x.Id != exitReasonsDto.Id && (x.ExitReason ?? string.Empty).Trim().ToLower() == (exitReasonsDto.ExitReason ?? string.Empty).Trim().ToLower(), ct);
            if (duplicateExitReason.Id == 0)
            {
                var result = await exitReasonsRepository.UpdateExitReasonsList(mapper.Map<MowExitReason>(exitReasonsDto), ct);
                if (result > 0)
                {
                    return ServiceOperationResult.CreateWithSuccess(result, ResponseMessagesList.RemarkAdded.GetDescription());
                }
            }
            return ServiceOperationResult.CreateWithFailure<int>(ResponseMessagesList.RemarkFailed.GetDescription());
        }
        public async Task<ServiceOperationPaginatedResult<IList<ExitReasonsDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto?.PaginationRequestDto ?? new PaginationRequestDto());
            var (exitReasonsList, pageInfo) = await exitReasonsRepository.GetFilteredData(paginationParams,Isactive,ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<ExitReasonsDto>>(exitReasonsList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<bool>> DeactivateExitReason(long id, CancellationToken ct)
        {
            var result = await exitReasonsRepository.DeactivateExitReason(id, ct);
            if (result)
            {
                return ServiceOperationResult.CreateWithSuccess(true, "Exit reason deactivated successfully.");
            }
            return ServiceOperationResult.CreateWithFailure<bool>("Failed to deactivate exit reason.");
        }
    }
}
