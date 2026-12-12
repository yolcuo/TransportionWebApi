using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;

namespace TransportionWebApi.Core.Models.Pagination
{
    public class PaginationRequest
    {
        [Range(1, int.MaxValue, ErrorMessage = ApiValidationKeys.PageNumberRange12147483647)]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100, ErrorMessage = ApiValidationKeys.PageSizeRange1100)]
        public int PageSize { get; set; } = 20;

        [MaxLength(200, ErrorMessage = ApiValidationKeys.SearchMaxLength200)]
        public string? Search { get; set; }

        [MaxLength(100, ErrorMessage = ApiValidationKeys.SortByMaxLength100)]
        public string? SortBy { get; set; }

        public bool SortDescending { get; set; } = true;

    }
}
