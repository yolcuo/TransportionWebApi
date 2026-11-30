using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TransportionWebApi.Entities.DTOs.CompanyAddress;

namespace TransportionWebApi.BL.Interfaces
{
    public interface ICompanyAddressService
    {
        Task<CompanyAddressDto?> GetByIdAsync(Guid id);

        Task<List<CompanyAddressDto>> GetAllAsync(Guid? companyId = null);

        Task<CompanyAddressDto> AddAsync(CreateCompanyAddressDto request);

        Task<CompanyAddressDto?> UpdateAsync(Guid id, UpdateCompanyAddressDto request);

        Task<bool> DeleteAsync(Guid id);
    }
}
