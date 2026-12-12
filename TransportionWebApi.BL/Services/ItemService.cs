using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Item;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class ItemService : IItemService
{
    private readonly IGenericRepository<Item> _item;
    private readonly IGenericRepository<ItemCategory> _itemCategory;
    private readonly IGenericRepository<TransportItem> _transportItem;
    private readonly IUnitOfWork _unitOfWork;
    public ItemService(IGenericRepository<Item> item, IGenericRepository<ItemCategory> itemCategory, IGenericRepository<TransportItem> transportItem, IUnitOfWork unitOfWork)
    {
        _item = item;
        _itemCategory = itemCategory;
        _transportItem = transportItem;
        _unitOfWork = unitOfWork;
    }
    public async Task<ItemDto?> GetByIdAsync(Guid id)
    {
        var entity = await _item.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<ItemDto>> GetAllAsync(Guid? categoryId = null, string? search = null)
    {
        if (categoryId == Guid.Empty) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.ItemCategoryId);
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var rows = await _item.GetAllAsync(x => (!categoryId.HasValue || x.CategoryId == categoryId.Value) && (search == null || x.Name.Contains(search) || x.Code.Contains(search)));
        var result = new List<ItemDto>();
        foreach (var row in rows.OrderBy(x => x.Name))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<ItemDto> AddAsync(CreateItemDto request)
    {
        ValidateRequest(request);
        var entity = new Item();
        var candidate = new Item
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            CategoryId = request.CategoryId,
            DefaultWidth = request.DefaultWidth,
            DefaultHeight = request.DefaultHeight,
            DefaultDepth = request.DefaultDepth,
            DefaultVolume = request.DefaultVolume,
            DefaultWeight = request.DefaultWeight,
            DefaultPrice = request.DefaultPrice,
            CanBeAssembled = request.CanBeAssembled,
            CanBeDisassembled = request.CanBeDisassembled,
            DefaultAssemblyPrice = request.DefaultAssemblyPrice,
            DefaultDisassemblyPrice = request.DefaultDisassemblyPrice,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.CategoryId = candidate.CategoryId;
        entity.DefaultWidth = candidate.DefaultWidth;
        entity.DefaultHeight = candidate.DefaultHeight;
        entity.DefaultDepth = candidate.DefaultDepth;
        entity.DefaultVolume = candidate.DefaultVolume;
        entity.DefaultWeight = candidate.DefaultWeight;
        entity.DefaultPrice = candidate.DefaultPrice;
        entity.CanBeAssembled = candidate.CanBeAssembled;
        entity.CanBeDisassembled = candidate.CanBeDisassembled;
        entity.DefaultAssemblyPrice = candidate.DefaultAssemblyPrice;
        entity.DefaultDisassemblyPrice = candidate.DefaultDisassemblyPrice;
        await _item.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<ItemDto?> UpdateAsync(Guid id, UpdateItemDto request)
    {
        ValidateRequest(request);
        var entity = await _item.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new Item
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            CategoryId = request.CategoryId,
            DefaultWidth = request.DefaultWidth,
            DefaultHeight = request.DefaultHeight,
            DefaultDepth = request.DefaultDepth,
            DefaultVolume = request.DefaultVolume,
            DefaultWeight = request.DefaultWeight,
            DefaultPrice = request.DefaultPrice,
            CanBeAssembled = request.CanBeAssembled,
            CanBeDisassembled = request.CanBeDisassembled,
            DefaultAssemblyPrice = request.DefaultAssemblyPrice,
            DefaultDisassemblyPrice = request.DefaultDisassemblyPrice,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.CategoryId = candidate.CategoryId;
        entity.DefaultWidth = candidate.DefaultWidth;
        entity.DefaultHeight = candidate.DefaultHeight;
        entity.DefaultDepth = candidate.DefaultDepth;
        entity.DefaultVolume = candidate.DefaultVolume;
        entity.DefaultWeight = candidate.DefaultWeight;
        entity.DefaultPrice = candidate.DefaultPrice;
        entity.CanBeAssembled = candidate.CanBeAssembled;
        entity.CanBeDisassembled = candidate.CanBeDisassembled;
        entity.DefaultAssemblyPrice = candidate.DefaultAssemblyPrice;
        entity.DefaultDisassemblyPrice = candidate.DefaultDisassemblyPrice;
        _item.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _item.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _transportItem.AnyAsync(x => x.ItemId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.TransportItem);
        _item.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(Item x)
    {
        if (x.CategoryId == Guid.Empty) throw new ValidationException(
    ApiMessageKeys.FieldRequired,
    ApiFieldKeys.ItemCategoryId);
        if (x.DefaultWidth < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultWidth);
        if (x.DefaultHeight < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultHeight);
        if (x.DefaultDepth < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultDepth);
        if (x.DefaultVolume < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultVolume);
        if (x.DefaultWeight < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultWeight);
        if (x.DefaultPrice < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultPrice);
        if (x.DefaultAssemblyPrice < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultAssemblyPrice);
        if (x.DefaultDisassemblyPrice < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.DefaultDisassemblyPrice);
        if (await _item.AnyAsync(y => y.Id != x.Id && y.Code == x.Code)) throw new ConflictException(ApiMessageKeys.DuplicateCode);
        if (await _itemCategory.GetByIdAsync(x.CategoryId) == null) throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.ItemCategory);
        if ((!x.CanBeAssembled && x.DefaultAssemblyPrice != 0) || (!x.CanBeDisassembled && x.DefaultDisassemblyPrice != 0)) throw new ValidationException(ApiMessageKeys.InvalidAssemblyPrices);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<ItemDto> MapAsync(Item x)
    {
        var category = await _itemCategory.GetByIdAsync(x.CategoryId);
        return new ItemDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            Name = x.Name,
            Code = x.Code,
            CategoryId = x.CategoryId,
            DefaultWidth = x.DefaultWidth,
            DefaultHeight = x.DefaultHeight,
            DefaultDepth = x.DefaultDepth,
            DefaultVolume = x.DefaultVolume,
            DefaultWeight = x.DefaultWeight,
            DefaultPrice = x.DefaultPrice,
            CanBeAssembled = x.CanBeAssembled,
            CanBeDisassembled = x.CanBeDisassembled,
            DefaultAssemblyPrice = x.DefaultAssemblyPrice,
            DefaultDisassemblyPrice = x.DefaultDisassemblyPrice,
            CategoryName = category?.Name ?? string.Empty,
        };
    }
    public async Task<PagedResult<ItemDto>> GetPagedAsync(
    ItemListRequest request,
    CancellationToken cancellationToken = default)
    {
        if (request.CategoryId == Guid.Empty)
            throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.ItemCategoryId);

        var search = Normalize(request.Search);
        var descending = request.SortDescending;

        Func<IQueryable<Item>,
            IOrderedQueryable<Item>> orderBy =
            request.SortBy?.Trim().ToLowerInvariant() switch
            {
                "name" => q => descending
                    ? q.OrderByDescending(x => x.Name)
                    : q.OrderBy(x => x.Name),

                "code" => q => descending
                    ? q.OrderByDescending(x => x.Code)
                    : q.OrderBy(x => x.Code),

                "defaultprice" => q => descending
                    ? q.OrderByDescending(x => x.DefaultPrice)
                    : q.OrderBy(x => x.DefaultPrice),

                "defaultweight" => q => descending
                    ? q.OrderByDescending(x => x.DefaultWeight)
                    : q.OrderBy(x => x.DefaultWeight),

                "defaultvolume" => q => descending
                    ? q.OrderByDescending(x => x.DefaultVolume)
                    : q.OrderBy(x => x.DefaultVolume),

                null or "" or "createddate" => q => descending
                    ? q.OrderByDescending(x => x.CreatedDate)
                    : q.OrderBy(x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            };

        var result = await _item.GetPagedAsync(
            request,
            orderBy,
            x =>
                (!request.CategoryId.HasValue ||
                 x.CategoryId == request.CategoryId.Value)
                &&
                (search == null ||
                 x.Name.Contains(search) ||
                 x.Code.Contains(search)),
            cancellationToken);

        return await result.MapItemsAsync(MapAsync);
    }
}
