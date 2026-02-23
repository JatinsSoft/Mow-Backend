using static MealsOnWheels.Shared.Enums.Enum;

namespace MealsOnWheels.Shared.DTO.Pagination
{
    public class PaginationRequestDto
    {
        public int PageNo { get; set; } = DefaultPageParams.PageNumber;
        public int PageSize { get; set; } = DefaultPageParams.MaxPageSize;
        public string? SortByColumns { get; set; }
    }
}
