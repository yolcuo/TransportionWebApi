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
using TransportionWebApi.Entities.DTOs.ItemCategory;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class ItemCategoryService : IItemCategoryService
{
    private readonly IGenericRepository<ItemCategory> _itemCategory;
    private readonly IGenericRepository<Item> _item;
    private readonly IUnitOfWork _unitOfWork;
    public ItemCategoryService(IGenericRepository<ItemCategory> itemCategory, IGenericRepository<Item> item, IUnitOfWork unitOfWork)
    {
        _itemCategory = itemCategory;
        _item = item;
        _unitOfWork = unitOfWork;
    }
    public async Task<ItemCategoryDto?> GetByIdAsync(Guid id)
    {
        var entity = await _itemCategory.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<ItemCategoryDto>> GetAllAsync()
    {
        var rows = await _itemCategory.GetAllAsync();
        var result = new List<ItemCategoryDto>();
        foreach (var row in rows.OrderBy(x => x.Name))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<ItemCategoryDto> AddAsync(CreateItemCategoryDto request)
    {
        ValidateRequest(request);
        var entity = new ItemCategory();
        var candidate = new ItemCategory
        {
            Name = request.Name.Trim(),
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        await _itemCategory.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<ItemCategoryDto?> UpdateAsync(Guid id, UpdateItemCategoryDto request)
    {
        ValidateRequest(request);
        var entity = await _itemCategory.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new ItemCategory
        {
            Name = request.Name.Trim(),
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        _itemCategory.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _itemCategory.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _item.AnyAsync(x => x.CategoryId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.Item);
        _itemCategory.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(ItemCategory x)
    {
        if (await _itemCategory.AnyAsync(y => y.Id != x.Id && y.Name == x.Name)) throw new ConflictException(ApiMessageKeys.DuplicateName);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<ItemCategoryDto> MapAsync(ItemCategory x)
    {
        return new ItemCategoryDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            Name = x.Name,
        };
    }
    public async Task<PagedResult<ItemCategoryDto>> GetPagedAsync(
    PaginationRequest request,
    CancellationToken cancellationToken = default)
    {
        var search = Normalize(request.Search);
        var descending = request.SortDescending;

        Func<IQueryable<ItemCategory>,
            IOrderedQueryable<ItemCategory>> orderBy =
            request.SortBy?.Trim().ToLowerInvariant() switch
            {
                "name" => q => descending
                    ? q.OrderByDescending(x => x.Name)
                    : q.OrderBy(x => x.Name),

                null or "" or "createddate" => q => descending
                    ? q.OrderByDescending(x => x.CreatedDate)
                    : q.OrderBy(x => x.CreatedDate),

                _ => throw new ValidationException(
                    ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            };

        var result = await _itemCategory.GetPagedAsync(
            request,
            orderBy,
            x => search == null ||
                 x.Name.Contains(search),
            cancellationToken);

        return await result.MapItemsAsync(MapAsync);
    }
}
