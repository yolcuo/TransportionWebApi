using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Entities.DTOs.Service;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class ServiceService : IServiceService
{
    private readonly IGenericRepository<Service> _service;
    private readonly IGenericRepository<TransportCartItem> _transportCartItem;
    private readonly IUnitOfWork _unitOfWork;
    public ServiceService(IGenericRepository<Service> service, IGenericRepository<TransportCartItem> transportCartItem, IUnitOfWork unitOfWork)
    {
        _service = service;
        _transportCartItem = transportCartItem;
        _unitOfWork = unitOfWork;
    }
    public async Task<ServiceDto?> GetByIdAsync(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<ServiceDto>> GetAllAsync(string? search = null)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var rows = await _service.GetAllAsync(x => (search == null || x.Name.Contains(search) || x.Code.Contains(search)));
        var result = new List<ServiceDto>();
        foreach (var row in rows.OrderBy(x => x.Name))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<ServiceDto> AddAsync(CreateServiceDto request)
    {
        ValidateRequest(request);
        var entity = new Service();
        var candidate = new Service
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            Description = Normalize(request.Description),
            PricingType = request.PricingType,
            UnitPrice = request.UnitPrice,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.Description = candidate.Description;
        entity.PricingType = candidate.PricingType;
        entity.UnitPrice = candidate.UnitPrice;
        await _service.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<ServiceDto?> UpdateAsync(Guid id, UpdateServiceDto request)
    {
        ValidateRequest(request);
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new Service
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            Description = Normalize(request.Description),
            PricingType = request.PricingType,
            UnitPrice = request.UnitPrice,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.Description = candidate.Description;
        entity.PricingType = candidate.PricingType;
        entity.UnitPrice = candidate.UnitPrice;
        _service.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _service.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _transportCartItem.AnyAsync(x => x.ServiceId == id)) throw new ConflictException("Record is referenced by TransportCartItem.");
        _service.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(Service x)
    {
        if (!Enum.IsDefined(x.PricingType)) throw new ValidationException("Invalid PricingType.");
        if (x.UnitPrice < 0) throw new ValidationException("UnitPrice cannot be negative.");
        if (await _service.AnyAsync(y => y.Id != x.Id && y.Code == x.Code)) throw new ConflictException("Duplicate Code.");
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? "Invalid value.").ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<ServiceDto> MapAsync(Service x)
    {
        return new ServiceDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            Name = x.Name,
            Code = x.Code,
            Description = x.Description,
            PricingType = x.PricingType,
            UnitPrice = x.UnitPrice,
        };
    }
}
