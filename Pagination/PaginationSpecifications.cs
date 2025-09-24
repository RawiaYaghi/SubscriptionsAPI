using System.ComponentModel.DataAnnotations;

namespace SubscriptionsAPI.Pagination
{
    public class PaginationSpecifications
    {
        [Range(1, 100, ErrorMessage = "Page Size must be between 1 and 100.")]

        public int PageSize { get; set; } = 10;

        [Range(1, 100, ErrorMessage = "Page number must be between 1 and 100.")]
        public int PageNum { get; set; } = 1; // Default 1
        public int recordsTotal = 0;
    }
}
