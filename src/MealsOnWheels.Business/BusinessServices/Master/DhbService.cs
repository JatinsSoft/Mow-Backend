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
    public class DhbService(IDhbRepository dhbRepository, IMapper mapper) : IDhbService
    {

        public async Task<ServiceOperationResult<long>> CreateOrUpdateDhb(DhbRequestDto entity, CancellationToken ct)
        {
            var result = await dhbRepository.CreateOrUpdateDhb(mapper.Map<DhbRequestDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result<0? ResponseMessagesList.DhbExist.GetDescription() : string.Empty);
            return data;
        }

        public async Task<ServiceOperationResult<bool>> DeleteDhb(RequestIdDto entity, CancellationToken ct)
        {
 
            MowDhb obj = (await dhbRepository.GetFirstOrDefault(x => x.Id == entity.Id,ct));
            if (obj != null)
            {
                 dhbRepository.Remove(obj);
                // await dhbRepository.SaveChanges(ct);
                 return ServiceOperationResult.CreateWithSuccess(true, string.Empty);
            }
            return ServiceOperationResult.CreateWithSuccess(false, string.Empty);
        }

        public async Task<ServiceOperationResult<List<MowDhb>>> GetDataAsync(CancellationToken ct)
        {
            var dhbData = await dhbRepository.GetAll(ct);
            var activeSortedDhb = dhbData?.Where(k => k.Status == StatusType.ActiveStatus.GetDescription()).OrderBy(k => k.DhbName).ToList();
            if (activeSortedDhb != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<MowDhb>>(activeSortedDhb), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<MowDhb>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationPaginatedResult<IList<DhbResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await dhbRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<DhbResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<DhbResponseDto>> DhbDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0) {
                var dhbData = await dhbRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(dhbData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<DhbResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<bool>> DeactivateDhb(long id, CancellationToken ct)
        {
            bool data = await dhbRepository.DeactivateDhb(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }
        public async Task<ServiceOperationResult<long>> GetMaxDhbIdAsync(CancellationToken ct)
        {
            try
            {
                // Call the repository method to get the maximum DhbId
                var maxDhbId = await dhbRepository.GetMaxDhbIdAsync(ct);

                // Return the result wrapped in a ServiceOperationResult
                return ServiceOperationResult.CreateWithSuccess(maxDhbId, ResponseMessagesList.MaximumDhbIdRetrieved.GetDescription());
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                Console.WriteLine($"An error occurred: {ex.Message}");

                // Return a failure result
                return ServiceOperationResult.CreateWithFailure<long>(ResponseMessagesList.ErrorRetrievingMaximumDhbId.GetDescription());
            }
        }
    }
}
