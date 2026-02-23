using AutoMapper;
using MealsOnWheels.Data.Entities.Master;
using MealsOnWheels.Data.Entities.UserManagement;
using MealsOnWheels.Data.Models.Master;
using MealsOnWheels.Data.Models.Pagination;
using MealsOnWheels.Data.MowModels;
using MealsOnWheels.Data.MOWModels;
using MealsOnWheels.Shared.DTO.Abstractions;
using MealsOnWheels.Shared.DTO.Client;
using MealsOnWheels.Shared.DTO.Dashboard;
using MealsOnWheels.Shared.DTO.MainData;
using MealsOnWheels.Shared.DTO.MasterData;
using MealsOnWheels.Shared.DTO.MasterData.SpecialInstruction;
using MealsOnWheels.Shared.DTO.PageSetting.MealPrice;
using MealsOnWheels.Shared.DTO.Pagination;
using MealsOnWheels.Shared.DTO.UserManagement;
using Module = MealsOnWheels.Data.Entities.UserManagement.Module;
using Permission = MealsOnWheels.Data.MOWModels.Permission;

namespace MealsOnWheels.Business.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMasters();
            MapUserManagement();
            MapPagination();

        }

        private void MapMasters()
        {

            CreateMap<CustomData, CustomDataDto>();
            CreateMap<CustomData, CustomDataDto>().ReverseMap();
            CreateMap<SubControlDataDto, SubControl>();
            CreateMap<SubControlDataDto, SubControl>().ReverseMap();
            CreateMap<EvidenceDataDto, Evidence>();
            CreateMap<EvidenceDataDto, Evidence>().ReverseMap();
            CreateMap<VendorDataDto, Vendor>().ReverseMap();
            CreateMap<DhbResponseDto, Dhb>().ReverseMap();
            CreateMap<ReferrerDto, Referrer>().ReverseMap();
            CreateMap<ReferrerDto, MowReferralSource>().ReverseMap();
            CreateMap<ReferrerResponseDto, MowReferralSource>().ReverseMap();
            CreateMap<MowKitchen, KitchenDataDto>().ReverseMap();
            CreateMap<MowExitReason, ExitReasonsDto>().ReverseMap();
            CreateMap<RoutesDto, Routes>().ReverseMap();
            CreateMap<MowRoute, RoutesDto>().ReverseMap();
            CreateMap<RoutesDto, Routes>().ReverseMap();
            CreateMap<MowRoute, RoutesDto>().ReverseMap();
            CreateMap<RoutesResponseDto, MowRoute>().ReverseMap();
<<<<<<< HEAD
            CreateMap<MowMealPriceNew, MealPriceResponseDto>().ReverseMap();
=======
            CreateMap<MowMealPrice, MealPriceResponseDto>().ReverseMap();
>>>>>>> b0ac141fd21e4aec64be6dfa605426eee54e3d89
            CreateMap<MowCity, CityResponseDto>().ReverseMap();
            CreateMap<MowSpecialInstruction, SpecialInstructionResponseDto>().ReverseMap();
            CreateMap<MowClient, ClientDetailsResponseDto>().ReverseMap();
            CreateMap<ClientSummary, ClientSummaryDto>().ReverseMap();
            CreateMap<MealSummary, MealSummaryDto>().ReverseMap();
            CreateMap<SmartqOrder, MealHistoryResponseDto>().ReverseMap();
        }

        private void MapUserManagement()
        {
            CreateMap<PermissionDto, Permission>();
            CreateMap<PermissionDto, Permission>().ReverseMap();
            CreateMap<ModuleDto, Module>();
            CreateMap<ModuleDto, Module>().ReverseMap();
            CreateMap<RoleDto, Role>();
            CreateMap<RoleDto, Role>().ReverseMap();
            CreateMap<UserResponseDataDto, User>();
            CreateMap<UserResponseDataDto, User>().ReverseMap();
            CreateMap<UserRequestDataDto, User>();
            CreateMap<UserRequestDataDto, User>().ReverseMap();
            CreateMap<UserDataDto, User>().ReverseMap();
            CreateMap<UserResponseDataDto, Role>();
            CreateMap<UserResponseDataDto, Role>().ReverseMap();
            CreateMap<RoutesDto, Routes>().ReverseMap();
        }

        private void MapPagination()
        {
            CreateMap<PaginationRequestDto, PaginationRequest>().ReverseMap();
            CreateMap<PaginationInformation, PaginationInformationDto>().ReverseMap();
            CreateMap<SearchParameterDto, SearchParameter>().ReverseMap();
        }
    }
}