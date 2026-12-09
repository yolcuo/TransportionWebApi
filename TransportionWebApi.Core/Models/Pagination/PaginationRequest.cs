using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Core.Models.Pagination
{
    public class PaginationRequest
    {
        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100)]
        public int PageSize { get; set; } = 20;

        [MaxLength(200)]
        public string? Search { get; set; }

        [MaxLength(100)]
        public string? SortBy { get; set; }

        public bool SortDescending { get; set; } = true;

    }
}
