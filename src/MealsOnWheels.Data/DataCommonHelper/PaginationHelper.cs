using MealsOnWheels.Data.Models.Pagination;

namespace MealsOnWheels.Data.DataCommonHelper
{
    public static class PaginationHelper
    {
        public static IQueryable<T> ApplyPagination<T>(IQueryable<T> query, PaginationRequest paginationRequestDto)
        {
            return query.Skip((paginationRequestDto.PageNo - 1) * paginationRequestDto.PageSize).Take(paginationRequestDto.PageSize);
        }
    }
}