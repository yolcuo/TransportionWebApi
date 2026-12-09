using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Company;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ICompanyService
    {
        Task<CompanyDto?> GetByIdAsync(Guid id);

        Task<List<CompanyDto>> GetAllAsync(string? search = null);

        Task<CompanyDto> AddAsync(CreateCompanyDto request);

        Task<CompanyDto?> UpdateAsync(Guid id, UpdateCompanyDto request);

        Task<bool> DeleteAsync(Guid id);
        Task<PagedResult<CompanyDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default);
    }
}
