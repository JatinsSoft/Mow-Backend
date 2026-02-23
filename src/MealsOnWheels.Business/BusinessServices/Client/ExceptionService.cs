using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Client;
using MealsOnWheels.Data.IRepository.Client;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.Client.Exception;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.BusinessServices.Client
{
    public class ExceptionService(IExceptionRepository exceptionRepository, IMapper mapper) : IExceptionService
    {
        public async Task<ServiceOperationResult<long>> CreateOrUpdateException(ExceptionResquestDto entity, CancellationToken ct)
        {
            var exceptionDetails = await exceptionRepository.CreateOrUpdateException(entity, ct);
            if(exceptionDetails == -1)
            {
                return ServiceOperationResult.CreateWithFailure<long>("Exception cannot overlap with another Exception");
            };
            return ServiceOperationResult.CreateWithSuccess(exceptionDetails);
        }

        public async Task<ServiceOperationResult<IList<ExceptionResponseDto>>> GetExceptionsByClientId(RequestIdDto clientId, CancellationToken ct)
        {
            var exceptionDetails = await exceptionRepository.GetExceptionsByClientId(clientId, ct);
            return ServiceOperationResult.CreateWithSuccess(exceptionDetails);

        }
        public async Task<ServiceOperationResult<ExceptionResquestDto>> GetExceptionsById(RequestIdDto Id, CancellationToken ct)
        {
            var exceptionDetails = await exceptionRepository.GetExceptionsById(Id, ct);
            return ServiceOperationResult.CreateWithSuccess(exceptionDetails);
        }

        public async Task<ServiceOperationResult<bool>> DeleteException(ExceptionDeleteDto entity, CancellationToken ct)
        {
            var exceptionDetails = await exceptionRepository.DeleteExceptions(entity, ct);
            if (exceptionDetails)
            {
                return ServiceOperationResult.CreateWithSuccess(true, string.Empty);
            }
            return ServiceOperationResult.CreateWithSuccess(false, string.Empty);
        }
        public async Task<ServiceOperationPaginatedResult<IList<ExceptionResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (exceptionDetails, pageInfo) = await exceptionRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!,paginationRequestDto.Search, paginationRequestDto.StartDate, paginationRequestDto.EndDate, paginationRequestDto.CreatedBy, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<ExceptionResponseDto>>(exceptionDetails),
            mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<KitchenRouteDto>> GetKitchenRoute(RequestIdDto id, CancellationToken ct)
        {
            var kitchenRouteData = await exceptionRepository.GetKitchenRoute(id, ct);
            return ServiceOperationResult.CreateWithSuccess(kitchenRouteData);
        }
    }
}
