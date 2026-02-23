using AutoMapper;
using MealsOnWheels.Business.IBusinessServices.ClientSequence;
using MealsOnWheels.Data.IRepository.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.Request;
using MealsOnWheels.Shared.OperationResult;
using static MealsOnWheels.Shared.Enums.Enum;


namespace MealsOnWheels.Business.BusinessServices.ClientSequence
{
    public class ClientSequenceService(IClientSequenceRepository clientSequenceRepository, IMapper mapper) : IClientSequenceService
    {

        public async Task<ServiceOperationResult<long>> UpdateClientSequence(ClientSequenceRequestDto entity, CancellationToken ct)
        {
            var result = await clientSequenceRepository.UpdateClientSequence(mapper.Map<ClientSequenceRequestDto>(entity), ct);
            var data = ServiceOperationResult.CreateWithSuccess(result, string.Empty);
            return data;
        }


        public async Task<ServiceOperationResult<List<MowClient>>> GetDataAsync(CancellationToken ct)
        {
            var editClientData = await clientSequenceRepository.GetAll(ct);
            if (editClientData != null)
            {
                return ServiceOperationResult.CreateWithSuccess(mapper.Map<List<MowClient>>(editClientData), string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<List<MowClient>>(ResponseMessagesList.NoRecordFound.GetDescription());
        }

        public async Task<ServiceOperationPaginatedResult<IList<ClientSequenceResponseDto>, PaginationInformationDto>> GetFilteredDataAsync(SearchPaginationRequestDto paginationRequestDto, CancellationToken ct)
        {
            bool Isactive = paginationRequestDto?.IsActive ?? true;
            var paginationParams = mapper.Map<PaginationRequest>(paginationRequestDto!.PaginationRequestDto);
            var (ApplicationList, pageInfo) = await clientSequenceRepository.GetFilteredData(paginationParams, paginationRequestDto.SearchByEntity!, Isactive, paginationRequestDto.Search, ct);
            return ServiceOperationPaginatedResult.CreateWithSuccess(mapper.Map<IList<ClientSequenceResponseDto>>(ApplicationList),
               mapper.Map<PaginationInformationDto>(pageInfo));
        }
        public async Task<ServiceOperationResult<ClientSequenceResponseDto>> ClientSequenceDetailById(RequestIdDto entity, CancellationToken ct)
        {
            if (entity.Id > 0)
            {
                var dhbData = await clientSequenceRepository.GetById(entity, ct);
                return ServiceOperationResult.CreateWithSuccess(dhbData, string.Empty);
            }
            return ServiceOperationResult.CreateWithFailure<ClientSequenceResponseDto>(ResponseMessagesList.NoRecordFound.GetDescription());
        }
        public async Task<ServiceOperationResult<List<MowRoute>>> GetRoutesByKitchenId(long id, CancellationToken ct)
        {
            var result = await clientSequenceRepository.GetRoutesByKitchenId(id, ct);
            if (result!=null)
            {
                var sorted = result.OrderBy(r => (r.RouteName ?? "").ToLower()).ToList();
                return ServiceOperationResult.CreateWithSuccess(sorted, ResponseMessagesList.RouteFound.GetDescription());
            }
            return ServiceOperationResult.CreateWithFailure< List<MowRoute>> (ResponseMessagesList.FaileddKitchen.GetDescription());
        }

        public async Task<ServiceOperationResult<List<MowClient>>> GetClientsByRouteId(long routeId, CancellationToken ct)
        {
            try
            {
                var clients = await clientSequenceRepository.GetClientsByRouteId(routeId, ct);

                if (clients != null && clients.Any())
                {
                    var sortedClients = clients.OrderBy(c => c.SequenceNo).ToList();

                    return ServiceOperationResult.CreateWithSuccess(sortedClients, "Clients fetched successfully.");
                }

                return ServiceOperationResult.CreateWithFailure<List<MowClient>>("No clients found for the given kitchen and its routes.");
            }
            catch (Exception ex)
            {
                return ServiceOperationResult.CreateWithFailure<List<MowClient>>($"An error occurred: {ex.Message}");
            }
        }



    }
}
