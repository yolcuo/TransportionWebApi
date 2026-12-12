using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.TransportItem;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;

namespace TransportionWebApi.BL.Services;

public class TransportItemService : ITransportItemService
{
    private readonly IGenericRepository<TransportItem> _transportItem;
    private readonly IGenericRepository<Transport> _transport;
    private readonly IGenericRepository<Item> _item;
    private readonly IUnitOfWork _unitOfWork;
    public TransportItemService(IGenericRepository<TransportItem> transportItem, IGenericRepository<Transport> transport, IGenericRepository<Item> item, IUnitOfWork unitOfWork)
    {
        _transportItem = transportItem;
        _transport = transport;
        _item = item;
        _unitOfWork = unitOfWork;
    }
    public async Task<TransportItemDto?> GetByIdAsync(Guid id)
    {
        var x = await _transportItem.GetByIdAsync(id);
        return x == null ? null : Map(x);
    }
    public async Task<List<TransportItemDto>> GetAllAsync(Guid transportId)
    {
        await GetTransport(transportId, false);
        return (await _transportItem.GetAllAsync(x => x.TransportId == transportId)).OrderBy(x => x.CreatedDate).Select(Map).ToList();
    }
    private async Task<Transport> GetTransport(Guid id, bool edit = true)
    {
        if (id == Guid.Empty) throw new ValidationException(ApiMessageKeys.FieldRequired, ApiFieldKeys.TransportId);
        var t = await _transport.GetByIdAsync(id) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Transport);
        if (edit && (t.Status == TransportStatus.Completed || t.Status == TransportStatus.Cancelled))
            throw new ConflictException(ApiMessageKeys.TransportClosed);
        return t;
    }
    private static decimal Number(decimal value, int scale = 2)
    {
        if (value < 0 || value > (scale == 6 ? 999999999999.999999m : 9999999999999999.99m))
            throw new ValidationException(ApiMessageKeys.NumericValueOutOfRange);
        return decimal.Round(value, scale, MidpointRounding.AwayFromZero);
    }
    private static TransportItemDto Map(TransportItem x) => new()
    {
        Id = x.Id,
        CreatedDate = x.CreatedDate,
        CreatedBy = x.CreatedBy,
        UpdatedDate = x.UpdatedDate,
        UpdatedBy = x.UpdatedBy,
        TransportId = x.TransportId,
        ItemId = x.ItemId,
        Quantity = x.Quantity,
        Width = x.Width,
        Height = x.Height,
        Depth = x.Depth,
        Volume = x.Volume,
        Weight = x.Weight,
        UnitPrice = x.UnitPrice,
        CalculatedAmount = x.CalculatedAmount,
        RequiresAssembly = x.RequiresAssembly,
        RequiresDisassembly = x.RequiresDisassembly,
        AssemblyAmount = x.AssemblyAmount,
        DisassemblyAmount = x.DisassemblyAmount,
        Name = x.Name
    };
    private async Task Apply(TransportItem x, int quantity, decimal? width, decimal? height, decimal? depth, decimal? volume, decimal? weight, bool assembly, bool disassembly)
    {
        var item = await _item.GetByIdAsync(x.ItemId) ?? throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Item);
        if (quantity <= 0) throw new ValidationException(ApiMessageKeys.FieldPositive, ApiFieldKeys.Quantity);
        if (item.DefaultVolume <= 0 || item.DefaultWeight <= 0) throw new ValidationException(ApiMessageKeys.CatalogVolumeWeightPositive);
        if (assembly && !item.CanBeAssembled || disassembly && !item.CanBeDisassembled) throw new ValidationException(ApiMessageKeys.AssemblyNotSupported);
        x.Width = Number(width ?? item.DefaultWidth);
        x.Height = Number(height ?? item.DefaultHeight);
        x.Depth = Number(depth ?? item.DefaultDepth);
        x.Weight = Number(weight ?? item.DefaultWeight);
        if (x.Width <= 0 || x.Height <= 0 || x.Depth <= 0 || x.Weight <= 0) throw new ValidationException(ApiMessageKeys.DimensionsWeightPositive);
        try
        {
            x.Volume = Number(x.Width * x.Height * x.Depth / 1000000m, 6);
            if (volume.HasValue && Number(volume.Value, 6) != x.Volume) throw new ValidationException(ApiMessageKeys.VolumeDimensionsMismatch);
            if (x.Volume <= 0) throw new ValidationException(ApiMessageKeys.FieldPositive, ApiFieldKeys.Volume);
            x.Quantity = quantity;
            x.UnitPrice = Number(item.DefaultPrice * (x.Volume / item.DefaultVolume + x.Weight / item.DefaultWeight) / 2m);
            x.CalculatedAmount = Number(x.UnitPrice * quantity);
            x.RequiresAssembly = assembly;
            x.RequiresDisassembly = disassembly;
            x.AssemblyAmount = assembly ? Number(item.DefaultAssemblyPrice * quantity) : 0;
            x.DisassemblyAmount = disassembly ? Number(item.DefaultDisassemblyPrice * quantity) : 0;
            x.Name = item.Name;
        }
        catch (OverflowException) { throw new ValidationException(ApiMessageKeys.ItemCalculationOverflow); }
    }
    private async Task Save(Transport t, Action change)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            change();
            await _unitOfWork.SaveChangesAsync();
            var items = await _transportItem.GetAllAsync(x => x.TransportId == t.Id);
            t.EstimatedTotalVolume = Number(items.Sum(x => x.Volume * x.Quantity), 6);
            t.EstimatedTotalWeight = Number(items.Sum(x => x.Weight * x.Quantity));
            _transport.Update(t);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();
        }
        catch { await _unitOfWork.RollbackTransactionAsync(); throw; }
    }
    public async Task<TransportItemDto> AddAsync(CreateTransportItemDto request)
    {
        var t = await GetTransport(request.TransportId);
        var x = new TransportItem { TransportId = t.Id, ItemId = request.ItemId };
        await Apply(x, request.Quantity, request.Width, request.Height, request.Depth, request.Volume, request.Weight, request.RequiresAssembly, request.RequiresDisassembly);
        await _transportItem.AddAsync(x);
        await Save(t, () => { });
        return Map(x);
    }
    public async Task<TransportItemDto?> UpdateAsync(Guid id, UpdateTransportItemDto request)
    {
        var x = await _transportItem.GetByIdAsync(id);
        if (x == null) return null;
        var t = await GetTransport(x.TransportId);
        await Apply(x, request.Quantity, request.Width ?? x.Width, request.Height ?? x.Height, request.Depth ?? x.Depth, request.Volume, request.Weight ?? x.Weight, request.RequiresAssembly, request.RequiresDisassembly);
        await Save(t, () => _transportItem.Update(x));
        return Map(x);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var x = await _transportItem.GetByIdAsync(id);
        if (x == null) return false;
        var t = await GetTransport(x.TransportId);
        await Save(t, () => _transportItem.Delete(x));
        return true;
    }
    public async Task<PagedResult<TransportItemDto>> GetPagedAsync(
    TransportItemListRequest request,
    CancellationToken cancellationToken = default)
    {
        await GetTransport(request.TransportId, false);

        var search = request.Search?.Trim();
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<TransportItem> Sort<TKey>(
            IQueryable<TransportItem> query,
            Expression<Func<TransportItem, TKey>> key)
            => request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);

        var result = await _transportItem.GetPagedAsync(
            request,
            query => sortBy switch
            {
                "name" => Sort(query, x => x.Name),
                "quantity" => Sort(query, x => x.Quantity),
                "unitprice" => Sort(query, x => x.UnitPrice),
                "volume" => Sort(query, x => x.Volume),
                "weight" => Sort(query, x => x.Weight),
                "calculatedamount" => Sort(query, x => x.CalculatedAmount),
                null or "" or "createddate" => Sort(query, x => x.CreatedDate),

                _ => throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },
            x => x.TransportId == request.TransportId
                && (!request.ItemId.HasValue ||
                    x.ItemId == request.ItemId.Value)
                && (!request.RequiresAssembly.HasValue ||
                    x.RequiresAssembly == request.RequiresAssembly.Value)
                && (!request.RequiresDisassembly.HasValue ||
                    x.RequiresDisassembly == request.RequiresDisassembly.Value)
                && (string.IsNullOrEmpty(search) ||
                    x.Name.Contains(search)),
            cancellationToken);

        return result.WithItems(
            result.Items.Select(Map).ToList());
    }
}
