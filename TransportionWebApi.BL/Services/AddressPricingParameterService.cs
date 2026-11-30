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
using TransportionWebApi.Entities.DTOs.AddressPricingParameter;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class AddressPricingParameterService : IAddressPricingParameterService
{
    private readonly IGenericRepository<AddressPricingParameter> _addressPricingParameter;
    private readonly IGenericRepository<PriceCalculation> _priceCalculation;
    private readonly IUnitOfWork _unitOfWork;
    public AddressPricingParameterService(IGenericRepository<AddressPricingParameter> addressPricingParameter, IGenericRepository<PriceCalculation> priceCalculation, IUnitOfWork unitOfWork)
    {
        _addressPricingParameter = addressPricingParameter;
        _priceCalculation = priceCalculation;
        _unitOfWork = unitOfWork;
    }
    public async Task<AddressPricingParameterDto?> GetByIdAsync(Guid id)
    {
        var entity = await _addressPricingParameter.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<AddressPricingParameterDto>> GetAllAsync(bool? isActive = null)
    {
        var rows = await _addressPricingParameter.GetAllAsync(x => (!isActive.HasValue || x.IsActive == isActive.Value));
        var result = new List<AddressPricingParameterDto>();
        foreach (var row in rows.OrderBy(x => x.ValidFrom))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<AddressPricingParameterDto> AddAsync(CreateAddressPricingParameterDto request)
    {
        ValidateRequest(request);
        var entity = new AddressPricingParameter();
        var candidate = new AddressPricingParameter
        {
            FloorPricePerFloor = request.FloorPricePerFloor,
            WalkingPricePerMeter = request.WalkingPricePerMeter,
            NoParkingAreaFee = request.NoParkingAreaFee,
            ParkingPermitFee = request.ParkingPermitFee,
            ExternalLiftFee = request.ExternalLiftFee,
            StreetClosureFee = request.StreetClosureFee,
            StreetClosurePermitFee = request.StreetClosurePermitFee,
            IsActive = request.IsActive,
            ValidFrom = request.ValidFrom,
            ValidUntil = request.ValidUntil,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.FloorPricePerFloor = candidate.FloorPricePerFloor;
        entity.WalkingPricePerMeter = candidate.WalkingPricePerMeter;
        entity.NoParkingAreaFee = candidate.NoParkingAreaFee;
        entity.ParkingPermitFee = candidate.ParkingPermitFee;
        entity.ExternalLiftFee = candidate.ExternalLiftFee;
        entity.StreetClosureFee = candidate.StreetClosureFee;
        entity.StreetClosurePermitFee = candidate.StreetClosurePermitFee;
        entity.IsActive = candidate.IsActive;
        entity.ValidFrom = candidate.ValidFrom;
        entity.ValidUntil = candidate.ValidUntil;
        await _addressPricingParameter.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<AddressPricingParameterDto?> UpdateAsync(Guid id, UpdateAddressPricingParameterDto request)
    {
        ValidateRequest(request);
        var entity = await _addressPricingParameter.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new AddressPricingParameter
        {
            FloorPricePerFloor = request.FloorPricePerFloor,
            WalkingPricePerMeter = request.WalkingPricePerMeter,
            NoParkingAreaFee = request.NoParkingAreaFee,
            ParkingPermitFee = request.ParkingPermitFee,
            ExternalLiftFee = request.ExternalLiftFee,
            StreetClosureFee = request.StreetClosureFee,
            StreetClosurePermitFee = request.StreetClosurePermitFee,
            IsActive = request.IsActive,
            ValidFrom = request.ValidFrom,
            ValidUntil = request.ValidUntil,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.FloorPricePerFloor = candidate.FloorPricePerFloor;
        entity.WalkingPricePerMeter = candidate.WalkingPricePerMeter;
        entity.NoParkingAreaFee = candidate.NoParkingAreaFee;
        entity.ParkingPermitFee = candidate.ParkingPermitFee;
        entity.ExternalLiftFee = candidate.ExternalLiftFee;
        entity.StreetClosureFee = candidate.StreetClosureFee;
        entity.StreetClosurePermitFee = candidate.StreetClosurePermitFee;
        entity.IsActive = candidate.IsActive;
        entity.ValidFrom = candidate.ValidFrom;
        entity.ValidUntil = candidate.ValidUntil;
        _addressPricingParameter.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _addressPricingParameter.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _priceCalculation.AnyAsync(x => x.AddressPricingParameterId == id)) throw new ConflictException("Record is referenced by PriceCalculation.");
        _addressPricingParameter.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(AddressPricingParameter x)
    {
        if (x.FloorPricePerFloor < 0) throw new ValidationException("FloorPricePerFloor cannot be negative.");
        if (x.WalkingPricePerMeter < 0) throw new ValidationException("WalkingPricePerMeter cannot be negative.");
        if (x.NoParkingAreaFee < 0) throw new ValidationException("NoParkingAreaFee cannot be negative.");
        if (x.ParkingPermitFee < 0) throw new ValidationException("ParkingPermitFee cannot be negative.");
        if (x.ExternalLiftFee < 0) throw new ValidationException("ExternalLiftFee cannot be negative.");
        if (x.StreetClosureFee < 0) throw new ValidationException("StreetClosureFee cannot be negative.");
        if (x.StreetClosurePermitFee < 0) throw new ValidationException("StreetClosurePermitFee cannot be negative.");
        if (x.ValidFrom == default || (x.ValidUntil.HasValue && x.ValidUntil.Value <= x.ValidFrom)) throw new ValidationException("Invalid validity interval.");
        if (await _addressPricingParameter.AnyAsync(y => y.Id != x.Id && y.ValidFrom == x.ValidFrom)) throw new ConflictException("Duplicate validity start.");
        if (x.IsActive && await _addressPricingParameter.AnyAsync(y => y.Id != x.Id && y.IsActive && (!x.ValidUntil.HasValue || y.ValidFrom < x.ValidUntil.Value) && (!y.ValidUntil.HasValue || x.ValidFrom < y.ValidUntil.Value))) throw new ConflictException("Overlapping active pricing intervals.");
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? "Invalid value.").ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<AddressPricingParameterDto> MapAsync(AddressPricingParameter x)
    {
        return new AddressPricingParameterDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            FloorPricePerFloor = x.FloorPricePerFloor,
            WalkingPricePerMeter = x.WalkingPricePerMeter,
            NoParkingAreaFee = x.NoParkingAreaFee,
            ParkingPermitFee = x.ParkingPermitFee,
            ExternalLiftFee = x.ExternalLiftFee,
            StreetClosureFee = x.StreetClosureFee,
            StreetClosurePermitFee = x.StreetClosurePermitFee,
            IsActive = x.IsActive,
            ValidFrom = x.ValidFrom,
            ValidUntil = x.ValidUntil,
        };
    }
}
