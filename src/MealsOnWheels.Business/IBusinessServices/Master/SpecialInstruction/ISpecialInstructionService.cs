using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;


namespace MealsOnWheels.Business.IBusinessServices.Master.SpecialInstruction
{
    public interface ISpecialInstructionService
    {
        Task<ServiceOperationResult<long>> CreateOrUpdateSpecialInstruction(SpecialInstructionRequestDto entity, CancellationToken ct);
        Task<ServiceOperationResult<List<SpecialInstructionResponseDto>>> GetDataAsync(CancellationToken ct);
        Task<ServiceOperationResult<SpecialInstructionResponseDto>> SpecialInstructionDetailById(RequestIdDto request, CancellationToken ct);
        Task<ServiceOperationResult<bool>> DeactivateSpecialInstruction(long id, CancellationToken ct); // Add this line
        Task<ServiceOperationResult<List<SpecialInstructionResponseDto>>> GetAllSpecialInstructionByStatus(string isActive, CancellationToken ct); // Add this line
        Task<ServiceOperationPaginatedResult<IList<SpecialInstructionResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct);
        Task<ServiceOperationResult<long>> GetMaxSpecialInstructionIdAsync(CancellationToken ct);

        Task<ServiceOperationResult<SpecialInstructionsByMealCategoryDto>> GetSpecialInstructionsMealTypeWiseAsync(CancellationToken ct);
    }
}
