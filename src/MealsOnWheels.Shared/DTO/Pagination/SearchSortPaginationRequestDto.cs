namespace MealsOnWheels.Shared.DTO.Pagination
{
    public class SearchPaginationRequestDto
    {
        public List<SearchParameterDto>? SearchParameterDto { get; set; }
        public PaginationRequestDto? PaginationRequestDto { get; set; }
        public string? SearchByEntity { get; set; }
        public bool? IsActive { get; set; }
        public string? Search { get; set; }
        public string? SortByColumns { get; set; }
        public string? StartDate { get; set; } = null;
        public string? EndDate { get; set; } = null;
        public long CreatedBy { get; set; }

    }
}
