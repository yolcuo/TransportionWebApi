using TransportionWebApi.Core.Constants;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Core.Models.Pagination;

namespace TransportionWebApi.Entities.DTOs.Permission;

public class PermissionListRequest : PaginationRequest
{
    [MaxLength(100, ErrorMessage = ApiValidationKeys.ModuleMaxLength100)]
    public string? Module { get; set; }

    public bool? IsActive { get; set; }
}