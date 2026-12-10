namespace CourseMaster.Shared
{
    public record Pagination
    {
        public int Page { get; init; }
        public int PageSize { get; init; }

        public int Skip { get; init; }

        public Pagination(int page, int pageSize)
        {
            Page = page;
            PageSize = pageSize;

            Skip = (Page - 1) * pageSize;
        }
    }
}
