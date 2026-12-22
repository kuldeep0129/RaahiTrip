namespace Application.Common.Pagination
{
    public class PagedRequest
    {
        private int _pageNumber = PaginationConstants.DefaultPageNumber;
        private int _pageSize = PaginationConstants.DefaultPageSize;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = Math.Clamp(value, 1,
                int.MaxValue / PaginationConstants.MaxPageSize);
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value < 1
                ? PaginationConstants.DefaultPageSize
                : Math.Min(value, PaginationConstants.MaxPageSize);
        }

        public string? Search { get; set; }
    }
}