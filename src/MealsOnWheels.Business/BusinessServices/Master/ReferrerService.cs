using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master
{
    public class ReferrerService : IReferrerService
    {
        private readonly IReferrerRepository referrerRepository;
        private readonly IMapper mapper;

        public ReferrerService(IReferrerRepository referrerRepository, IMapper mapper)
        {
            this.referrerRepository = referrerRepository;
            this.mapper = mapper;
        }

        public async Task<ServiceOperationResult<long>> CreateOrUpdateReferrer(ReferrerDto entity, CancellationToken ct)
        {
            var result = await referrerRepository.CreateOrUpdateReferrer(entity, ct);
            return ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.ReferralExist.GetDescription() : string.Empty);
        }

        public async Task<ServiceOperationResult<bool>> DeleteReferrer(RequestIdDto entity, CancellationToken ct)
        {
            MowReferralSource obj = await referrerRepository.GetFirstOrDefault(x => x.Id == entity.Id, ct);
            if (obj != null)
            {
                referrerRepository.Remove(obj);
                return ServiceOperationResult.CreateWithSuccess(true, string.Empty);
            }
            return ServiceOperationResult.CreateWithSuccess(false, string.Empty);
        }

        public async Task<ServiceOperationResult<List<ReferrerResponseDto>>> GetDataAsync(CancellationToken ct)
        {
            var referrerData = await referrerRepository.GetAll(ct);

            if (referrerData != null)
            {
                var activeSortedData = referrerData
                    .Where(r => r.Status == StatusType.ActiveStatus.GetDescription())             
                    .OrderBy(r => r.ReferrerName)          
                    .ToList();
                if (activeSortedData.Any())
                {
                    var mappedResult = mapper.Map<List<ReferrerResponseDto>>(activeSortedData);
                    return ServiceOperationResult.CreateWithSuccess(mappedResult, string.Empty);
                }
            }

            return ServiceOperationResult.CreateWithFailure<List<ReferrerResponseDto>>(
                ResponseMessagesList.NoRecordFound.GetDescription()
            );
        }

        public async Task<ServiceOperationResult<ReferrerResponseDto>> ReferrerDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var referrerData = await referrerRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<ReferrerResponseDto>(referrerData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<ReferrerResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<bool>> DeactivateReferrer(long id, CancellationToken ct)
        {
            await referrerRepository.DeactivateReferrer(id, ct);
            return ServiceOperationResult.CreateWithSuccess(true, string.Empty);
        }

        public async Task<ServiceOperationResult<List<ReferrerResponseDto>>> GetAllReferrersByStatus(string isActive, CancellationToken ct)
        {
            var referrerData = await referrerRepository.GetAllReferrersByStatus(isActive, ct);
            return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<ReferrerResponseDto>>(referrerData), string.Empty);
        }

        public async Task<ServiceOperationPaginatedResult<IList<ReferrerResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await referrerRepository.GetFilteredData(paginationParams, paginationRequestDto!.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<ReferrerResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }

        public async Task<ServiceOperationResult<long>> GetMaxReferralIdAsync(CancellationToken ct)
        {
            try
            {
                // Call the repository method to get the maximum ReferralId
                var maxReferralId = await referrerRepository.GetMaxReferralIdAsync(ct);

                // Return the result wrapped in a ServiceOperationResult   
                return ServiceOperationResult.CreateWithSuccess(maxReferralId, ResponseMessagesList.MaximumReferralIdSuccessfully.GetDescription());
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");

                // Return a failure result   
                return ServiceOperationResult.CreateWithFailure<long>(ResponseMessagesList.ErrorReferrerIdRetrive.GetDescription());
            }
        }
    }
}
