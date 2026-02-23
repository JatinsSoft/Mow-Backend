using MealsOnWheels.Data.IRepository.UserManagement;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.Request;

namespace MealsOnWheels.Data.IRepository.Master.SpecialInstruction
{
    

    public interface ISpecialInstructionRepository : IMowRepository<MowSpecialInstruction>
    {
    
        Task<long> CreateOrUpdateSpecialInstruction(SpecialInstructionRequestDto entity, CancellationToken ct);
        Task<SpecialInstructionResponseDto> GetById(RequestIdDto dto, CancellationToken ct);
        Task DeactivateSpecialInstruction(long id, CancellationToken ct);  
        Task<List<MowSpecialInstruction>> GetAllSpecialInstructionByStatus(string isActive, CancellationToken ct);  
        Task<(IList<SpecialInstructionResponseDto>, PaginationInformation pageInfo)> GetFilteredData(PaginationRequest paginationRequestDto, string searchDto, bool isActive, string? search, CancellationToken ct);
        Task<SpecialInstructionsByMealCategoryDto> GetSpecialInstructionsMealTypeWiseAsync(CancellationToken ct);
        Task<long> GetMaxSpecialInstructionIdAsync(CancellationToken ct);

    }
}
