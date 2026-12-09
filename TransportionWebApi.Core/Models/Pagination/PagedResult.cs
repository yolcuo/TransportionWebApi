namespace TransportionWebApi.Core.Models.Pagination
{
    public class PagedResult<T>
    {
        public List<T> Items { get; set; } = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; } = 20;

        public int TotalCount { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalCount / PageSize);

        public bool HasPreviousPage =>
            PageNumber > 1;

        public bool HasNextPage =>
            PageNumber < TotalPages;

        public PagedResult<TResult> WithItems<TResult>(
    List<TResult> items)
        {
            return new PagedResult<TResult>
            {
                Items = items,
                PageNumber = PageNumber,
                PageSize = PageSize,
                TotalCount = TotalCount
            };
        }
        public async Task<PagedResult<TResult>> MapItemsAsync<TResult>(
    Func<T, Task<TResult>> mapper)
        {
            var items = new List<TResult>();

            foreach (var item in Items)
            {
                items.Add(await mapper(item));
            }

            return WithItems(items);
        }
    }
}