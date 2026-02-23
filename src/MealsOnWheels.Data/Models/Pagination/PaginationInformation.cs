namespace MealsOnWheels.Data.Models.Pagination
{
    public class PaginationInformation
    {

        public PaginationInformation(int count, int pageNumber, int pageSize)
        {
            CurrentPage = pageNumber;
            TotalPages = CountPages(count, pageSize);
            PageSize = pageSize;
            TotalCount = count;
        }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

        private static int CountPages(int count, int pageSize)
        {
            int pages = (int)Math.Ceiling(count / (double)pageSize);
            if (pages < 0) { pages = 0; }
            return pages;
        }
    }
   
}
