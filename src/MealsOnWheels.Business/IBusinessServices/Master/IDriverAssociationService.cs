using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Master
{
    public interface IDriverAssociationService
    {
        Task<ServiceOperationResult<List<MowDriverAssociation>>> GetDataAsync(CancellationToken ct);

        Task<ServiceOperationResult<long>> CreateOrUpdateDriverAssociation(DriverAssociationDto entity, CancellationToken ct);
        Task<ServiceOperationResult<DriverAssociationResponseDto>> DriverAssociationDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationPaginatedResult<IList<DriverAssociationResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);

        Task<ServiceOperationResult<bool>> DeactivateDriverAssociation(long id, CancellationToken ct); 

    }
}
