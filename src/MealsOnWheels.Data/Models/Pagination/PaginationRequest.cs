namespace MealsOnWheels.Data.Models.Pagination
{
    public class PaginationRequest
    {
        public int PageNo { get; set; }
        public int PageSize { get; set; }
        public string? SortByColumns { get; set; }
        public string? DhbName { get; set; }
    }
}
