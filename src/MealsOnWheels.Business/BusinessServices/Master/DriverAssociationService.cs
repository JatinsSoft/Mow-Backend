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
    public class DriverAssociationService(IDriverAssociationRepository driverRepository, IMapper mapper) : IDriverAssociationService
    {
        public async Task<ServiceOperationResult<long>> CreateOrUpdateDriverAssociation(DriverAssociationDto entity, CancellationToken ct)
        {
            var result = await driverRepository.CreateOrUpdateDriverAssociation(mapper.Map<DriverAssociationDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, result < 0 ? ResponseMessagesList.DriverAssociationExist.GetDescription() : string.Empty);

            return data;
        }


        public async Task<ServiceOperationResult<List<MowDriverAssociation>>> GetDataAsync(CancellationToken ct)
        {
            
            var driverAssociationData = await driverRepository.GetAll(
               ct,
               includeProperties: null,
               whereCondition: "Status",
               whereConditionValue: StatusType.ActiveStatus.GetDescription()
           );

            if (driverAssociationData != null && driverAssociationData.Any())
            {
                var sortedData = driverAssociationData.OrderBy(x => x.Name).ToList();
                return ServiceOperationResult.CreateWithSuccess(
                    mapper.Map<List<MowDriverAssociation>>(sortedData),
                    string.Empty
                );
            }

            return ServiceOperationResult.CreateWithFailure<List<MowDriverAssociation>>(
                ResponseMessagesList.NoRecordFound.GetDescription()
            );
        }


        public async Task<ServiceOperationPaginatedResult<IList<DriverAssociationResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await driverRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<DriverAssociationResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<DriverAssociationResponseDto>> DriverAssociationDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var driverAssociationData = await driverRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(driverAssociationData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<DriverAssociationResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationResult<bool>> DeactivateDriverAssociation(long id, CancellationToken ct)
        {
            bool data = await driverRepository.DeactivateDriverAssociation(id, ct);
            return ServiceOperationResult.CreateWithSuccess(data, string.Empty);
        }
    }

}
