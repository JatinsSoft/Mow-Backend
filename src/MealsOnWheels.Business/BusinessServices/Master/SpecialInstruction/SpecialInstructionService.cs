using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master.SpecialInstruction;
using MealsOnWheels.Data.IRepository.Master.SpecialInstruction;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master.SpecialInstruction
{
    

    public class SpecialInstructionService : ISpecialInstructionService
    {
        private readonly ISpecialInstructionRepository specialInstruction;
        private readonly IMapper mapper;

        public SpecialInstructionService(ISpecialInstructionRepository specialInstructionRepository, IMapper mapper)
        {
            this.specialInstruction = specialInstructionRepository;
            this.mapper = mapper;
        }

        public async Task<ServiceOperationResult<long>> CreateOrUpdateSpecialInstruction(SpecialInstructionRequestDto entity, CancellationToken ct)
        {
            var result = await specialInstruction.CreateOrUpdateSpecialInstruction(entity, ct);
            return ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.SpecialInstructionExist.GetDescription() : string.Empty);
        }


        public async Task<ServiceOperationResult<List<SpecialInstructionResponseDto>>> GetDataAsync(CancellationToken ct)
        {
            var specialInsDataData = await specialInstruction.GetAll(ct);
            if (specialInsDataData != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<SpecialInstructionResponseDto>>(specialInsDataData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<SpecialInstructionResponseDto>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<SpecialInstructionResponseDto>> SpecialInstructionDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var specialInsDataData = await specialInstruction.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<SpecialInstructionResponseDto>(specialInsDataData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<SpecialInstructionResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<bool>> DeactivateSpecialInstruction(long id, CancellationToken ct)
        {
            await specialInstruction.DeactivateSpecialInstruction(id, ct);
            return ServiceOperationResult.CreateWithSuccess(true, string.Empty);
        }

        public async Task<ServiceOperationResult<List<SpecialInstructionResponseDto>>> GetAllSpecialInstructionByStatus(string isActive, CancellationToken ct)
        {
            var referrerData = await specialInstruction.GetAllSpecialInstructionByStatus(isActive, ct);
            return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<SpecialInstructionResponseDto>>(referrerData), string.Empty);
        }

        public async Task<ServiceOperationPaginatedResult<IList<SpecialInstructionResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await specialInstruction.GetFilteredData(paginationParams, paginationRequestDto!.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<SpecialInstructionResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }

        public async Task<ServiceOperationResult<SpecialInstructionsByMealCategoryDto>> GetSpecialInstructionsMealTypeWiseAsync(CancellationToken ct)
        {
            try
            {
                // Call the repository function
                var groupedSpecialInstructions = await specialInstruction.GetSpecialInstructionsMealTypeWiseAsync(ct);

                // Return the result wrapped in a ServiceOperationResult
                return ServiceOperationResult.CreateWithSuccess(groupedSpecialInstructions, ResponseMessagesList.SpecialInstructionsRetrievedSuccessfully.GetDescription());
            }
            catch (Exception ex)
            {
                // Log the exception if needed
                return ServiceOperationResult.CreateWithFailure<SpecialInstructionsByMealCategoryDto>($"An error occurred: {ex.Message}");
            }
        }
        public async Task<ServiceOperationResult<long>> GetMaxSpecialInstructionIdAsync(CancellationToken ct)
        {
            try
            {
                var maxSpecialInstructionId = await specialInstruction.GetMaxSpecialInstructionIdAsync(ct);
                return ServiceOperationResult.CreateWithSuccess(maxSpecialInstructionId, ResponseMessagesList.MaximumSplInstIdRetrievedSuccessfully.GetDescription());
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}"); 
                return ServiceOperationResult.CreateWithFailure<long>(ResponseMessagesList.ErrorSpecialInsIdRetrive.GetDescription());
            }
        }
    }
}
