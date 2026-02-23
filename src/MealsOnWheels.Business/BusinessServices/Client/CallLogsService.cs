using MealsOnWheels.Data.RequestEnum;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using AutoMapper;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Data.IRepository.Client;

namespace MealsOnWheels.Business.BusinessServices.Client
{

    public class CallLogsService(ICallLogsRepository clientRepository, IMapper mapper) : ICallLogsService
    {


        public async Task<ServiceOperationResult<long>> AddCallLog(CallLogRequestDto callLog, CancellationToken ct)
        {


            var result = await clientRepository.AddCallLog(callLog, ct);
            return ServiceOperationResult.CreateWithSuccess(result, result > 0 ? RequestEnum.ResponseMessages.CallLogSave.GetDescription() : RequestEnum.ResponseMessages.Failed.GetDescription());
        }

        public async Task<ServiceOperationResult<List<CallLogDto>>> GetCallLogsByClientId(RequestIdDto idDto, CancellationToken ct)
        {
            var callLogs = await clientRepository.GetCallLogsByClientId(idDto, ct);
            return ServiceOperationResult.CreateWithSuccess(callLogs);
        }

        public async Task<ServiceOperationPaginatedResult<IList<CallLogDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await clientRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive,
                                                                    paginationRequestDto.Search, paginationRequestDto.StartDate, paginationRequestDto.EndDate, paginationRequestDto.CreatedBy, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<CallLogDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<bool>> DeleteCallLog(DeleteCallLogDto id, CancellationToken ct)
        {
            bool data = await clientRepository.DeleteCallLog(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, data ? RequestEnum.ResponseMessages.CallLogDeleted.GetDescription() : RequestEnum.ResponseMessages.Failed.GetDescription());
        }
    }
}
