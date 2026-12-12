using TransportionWebApi.Core.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Company;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class CompanyService : ICompanyService
{
    private readonly IGenericRepository<Company> _company;
    private readonly IGenericRepository<CompanyAddress> _companyAddress;
    private readonly IGenericRepository<TransportAssignment> _transportAssignment;
    private readonly IGenericRepository<PriceCalculation> _priceCalculation;
    private readonly IUnitOfWork _unitOfWork;
    public CompanyService(IGenericRepository<Company> company, IGenericRepository<CompanyAddress> companyAddress, IGenericRepository<TransportAssignment> transportAssignment, IGenericRepository<PriceCalculation> priceCalculation, IUnitOfWork unitOfWork)
    {
        _company = company;
        _companyAddress = companyAddress;
        _transportAssignment = transportAssignment;
        _priceCalculation = priceCalculation;
        _unitOfWork = unitOfWork;
    }
    public async Task<CompanyDto?> GetByIdAsync(Guid id)
    {
        var entity = await _company.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<CompanyDto>> GetAllAsync(string? search = null)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var rows = await _company.GetAllAsync(x => (search == null || x.Name.Contains(search) || x.Code.Contains(search)));
        var result = new List<CompanyDto>();
        foreach (var row in rows.OrderBy(x => x.Name))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<CompanyDto> AddAsync(CreateCompanyDto request)
    {
        ValidateRequest(request);
        var entity = new Company();
        var candidate = new Company
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            TaxNo = Normalize(request.TaxNo),
            TaxOffice = Normalize(request.TaxOffice),
            Telephone = Normalize(request.Telephone),
            Email = Normalize(request.Email),
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.TaxNo = candidate.TaxNo;
        entity.TaxOffice = candidate.TaxOffice;
        entity.Telephone = candidate.Telephone;
        entity.Email = candidate.Email;
        await _company.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<CompanyDto?> UpdateAsync(Guid id, UpdateCompanyDto request)
    {
        ValidateRequest(request);
        var entity = await _company.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new Company
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            TaxNo = Normalize(request.TaxNo),
            TaxOffice = Normalize(request.TaxOffice),
            Telephone = Normalize(request.Telephone),
            Email = Normalize(request.Email),
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.TaxNo = candidate.TaxNo;
        entity.TaxOffice = candidate.TaxOffice;
        entity.Telephone = candidate.Telephone;
        entity.Email = candidate.Email;
        _company.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _company.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _companyAddress.AnyAsync(x => x.CompanyId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.CompanyAddress);
        if (await _transportAssignment.AnyAsync(x => x.CompanyId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.TransportAssignment);
        if (await _priceCalculation.AnyAsync(x => x.CompanyId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.PriceCalculation);
        _company.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(Company x)
    {
        if (await _company.AnyAsync(y => y.Id != x.Id && y.Code == x.Code)) throw new ConflictException(ApiMessageKeys.DuplicateCode);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<CompanyDto> MapAsync(Company x)
    {
        return new CompanyDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            Name = x.Name,
            Code = x.Code,
            TaxNo = x.TaxNo,
            TaxOffice = x.TaxOffice,
            Telephone = x.Telephone,
            Email = x.Email,
        };


    }
    public async Task<PagedResult<CompanyDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default)
    {
        var search = request.Search?.Trim();
        var descending = request.SortDescending;

        Func<IQueryable<Company>,
            IOrderedQueryable<Company>> orderBy =
            request.SortBy?.Trim().ToLowerInvariant() switch
            {
                "name" => q => descending
                    ? q.OrderByDescending(x => x.Name)
                    : q.OrderBy(x => x.Name),

                "code" => q => descending
                    ? q.OrderByDescending(x => x.Code)
                    : q.OrderBy(x => x.Code),

                "taxno" => q => descending
                    ? q.OrderByDescending(x => x.TaxNo)
                    : q.OrderBy(x => x.TaxNo),

                null or "" or "createddate" => q => descending
                    ? q.OrderByDescending(x => x.CreatedDate)
                    : q.OrderBy(x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            };

        var result = await _company.GetPagedAsync(
            request,
            orderBy,
            x =>
                string.IsNullOrEmpty(search) ||

                x.Name.Contains(search) ||

                x.Code.Contains(search) ||

                (x.TaxNo != null &&
                 x.TaxNo.Contains(search)) ||

                (x.Telephone != null &&
                 x.Telephone.Contains(search)) ||

                (x.Email != null &&
                 x.Email.Contains(search)),
            cancellationToken);

        var items = new List<CompanyDto>();

        foreach (var row in result.Items)
        {
            items.Add(await MapAsync(row));
        }

        return result.WithItems(items);
    }
}
