namespace SubscriptionsAPI.Pagination
{
    public class EnhancedPaginator<T>
    {
        public int Limit { get; set; }
        public int RecordsFilteredCount { get; set; }

        public int RecordsTotal { get; set; }

        public int PageCount => (int)Math.Ceiling((float)RecordsFilteredCount / Limit);

        public IEnumerable<T> Data { get; set; }
    }
}
