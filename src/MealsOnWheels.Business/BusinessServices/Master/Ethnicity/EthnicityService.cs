using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.Master.Ethnicity;
using MealsOnWheels.Data.IRepository.Master.Ethnicity;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Business.BusinessServices.Master.Ethnicity
{
 
    public class EthnicityService(IEthnicityRepository ethencityRepository, IMapper mapper) : IEthnicityService
    {
        public async Task<ServiceOperationResult<long>> CreateOrUpdateEthnicity(EthnicityRequestDataDto entity, CancellationToken ct)
        {
            var result = await ethencityRepository.CreateOrUpdateEthnicity(mapper.Map<EthnicityRequestDataDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result<0? ResponseMessagesList.EthnicityExist.GetDescription() : string.Empty);
            return data;
        }

        public async Task<ServiceOperationResult<List<MowEthnicity>>> GetDataAsync(CancellationToken ct)
        {
            var ethencityData = await ethencityRepository.GetAll(ct);

            if (ethencityData != null && ethencityData.Any())
            {
                var sortedData = ethencityData.OrderBy(e => e.Name).ToList();

                return ServiceOperationResult.CreateWithSuccess(
                    mapper.Map<List<MowEthnicity>>(sortedData),
                    string.Empty
                );
            }

            return ServiceOperationResult.CreateWithFailure<List<MowEthnicity>>(
                ResponseMessagesList.NoRecordFound.GetDescription()
            );
        }


        public async Task<ServiceOperationPaginatedResult<IList<EthnicityResponseDataDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await ethencityRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<EthnicityResponseDataDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<EthnicityResponseDataDto>> EthnicityDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var ethencityData = await ethencityRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(ethencityData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<EthnicityResponseDataDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<bool>> DeleteEthnicity(long id, CancellationToken ct)
        {
            bool data = await ethencityRepository.DeleteEthnicity(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }

    }
}
