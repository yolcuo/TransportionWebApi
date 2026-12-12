using TransportionWebApi.Core.Constants;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Interfaces;
using TransportionWebApi.Core.Interfaces.Repositories;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Entities.DTOs.Product;
using TransportionWebApi.Entities.Entities;
using TransportionWebApi.Entities.Enums;
using ValidationException = TransportionWebApi.Core.Exceptions.ValidationException;

namespace TransportionWebApi.BL.Services;

public class ProductService : IProductService
{
    private readonly IGenericRepository<Product> _product;
    private readonly IGenericRepository<TransportCartItem> _transportCartItem;
    private readonly IUnitOfWork _unitOfWork;
    public ProductService(IGenericRepository<Product> product, IGenericRepository<TransportCartItem> transportCartItem, IUnitOfWork unitOfWork)
    {
        _product = product;
        _transportCartItem = transportCartItem;
        _unitOfWork = unitOfWork;
    }
    public async Task<ProductDto?> GetByIdAsync(Guid id)
    {
        var entity = await _product.GetByIdAsync(id);
        return entity == null ? null : await MapAsync(entity);
    }
    public async Task<List<ProductDto>> GetAllAsync(string? search = null)
    {
        search = string.IsNullOrWhiteSpace(search) ? null : search.Trim();
        var rows = await _product.GetAllAsync(x => (search == null || x.Name.Contains(search) || x.Code.Contains(search)));
        var result = new List<ProductDto>();
        foreach (var row in rows.OrderBy(x => x.Name))
            result.Add(await MapAsync(row));
        return result;
    }
    public async Task<ProductDto> AddAsync(CreateProductDto request)
    {
        ValidateRequest(request);
        var entity = new Product();
        var candidate = new Product
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            Description = Normalize(request.Description),
            CanBeSold = request.CanBeSold,
            CanBeRented = request.CanBeRented,
            SalePrice = request.SalePrice,
            RentalPrice = request.RentalPrice,
            RentalPriceType = request.RentalPriceType,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.Description = candidate.Description;
        entity.CanBeSold = candidate.CanBeSold;
        entity.CanBeRented = candidate.CanBeRented;
        entity.SalePrice = candidate.SalePrice;
        entity.RentalPrice = candidate.RentalPrice;
        entity.RentalPriceType = candidate.RentalPriceType;
        await _product.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<ProductDto?> UpdateAsync(Guid id, UpdateProductDto request)
    {
        ValidateRequest(request);
        var entity = await _product.GetByIdAsync(id);
        if (entity == null) return null;
        var candidate = new Product
        {
            Name = request.Name.Trim(),
            Code = request.Code.Trim(),
            Description = Normalize(request.Description),
            CanBeSold = request.CanBeSold,
            CanBeRented = request.CanBeRented,
            SalePrice = request.SalePrice,
            RentalPrice = request.RentalPrice,
            RentalPriceType = request.RentalPriceType,
        };
        candidate.Id = entity.Id;
        await ValidateAsync(candidate);
        entity.Name = candidate.Name;
        entity.Code = candidate.Code;
        entity.Description = candidate.Description;
        entity.CanBeSold = candidate.CanBeSold;
        entity.CanBeRented = candidate.CanBeRented;
        entity.SalePrice = candidate.SalePrice;
        entity.RentalPrice = candidate.RentalPrice;
        entity.RentalPriceType = candidate.RentalPriceType;
        _product.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return await MapAsync(entity);
    }
    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _product.GetByIdAsync(id);
        if (entity == null) return false;
        if (await _transportCartItem.AnyAsync(x => x.ProductId == id)) throw new ConflictException(ApiMessageKeys.RecordReferenced, ApiEntityKeys.TransportCartItem);
        _product.Delete(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
    private async Task ValidateAsync(Product x)
    {
        if (x.SalePrice < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.SalePrice);
        if (x.RentalPrice < 0) throw new ValidationException(ApiMessageKeys.FieldNonNegative, ApiFieldKeys.RentalPrice);
        if (x.RentalPriceType.HasValue && !Enum.IsDefined(x.RentalPriceType.Value)) throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.RentalPriceType);
        if (await _product.AnyAsync(y => y.Id != x.Id && y.Code == x.Code)) throw new ConflictException(ApiMessageKeys.DuplicateCode);
        if (!x.CanBeSold && !x.CanBeRented) throw new ValidationException(ApiMessageKeys.ProductSaleOrRentalRequired);
        if (x.CanBeSold != x.SalePrice.HasValue || x.CanBeRented != x.RentalPrice.HasValue || x.CanBeRented != x.RentalPriceType.HasValue) throw new ValidationException(ApiMessageKeys.InconsistentProductPricing);
    }
    private static void ValidateRequest(object request)
    {
        var errors = new List<ValidationResult>();
        if (!Validator.TryValidateObject(request, new ValidationContext(request), errors, true))
            throw new ValidationException(errors.Select(x => x.ErrorMessage ?? ApiMessageKeys.InvalidRequestValue).ToList());
    }
    private static string? Normalize(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    private async Task<ProductDto> MapAsync(Product x)
    {
        return new ProductDto
        {
            Id = x.Id,
            CreatedDate = x.CreatedDate,
            CreatedBy = x.CreatedBy,
            UpdatedDate = x.UpdatedDate,
            UpdatedBy = x.UpdatedBy,
            Name = x.Name,
            Code = x.Code,
            Description = x.Description,
            CanBeSold = x.CanBeSold,
            CanBeRented = x.CanBeRented,
            SalePrice = x.SalePrice,
            RentalPrice = x.RentalPrice,
            RentalPriceType = x.RentalPriceType,
        };
    }
    public async Task<PagedResult<ProductDto>> GetPagedAsync(
    ProductListRequest request,
    CancellationToken cancellationToken = default)
    {
        var search = request.Search?.Trim();
        var sortBy = request.SortBy?.Trim().ToLowerInvariant();

        IOrderedQueryable<Product> Sort<TKey>(
            IQueryable<Product> query,
            Expression<Func<Product, TKey>> key)
            => request.SortDescending
                ? query.OrderByDescending(key)
                : query.OrderBy(key);

        var result = await _product.GetPagedAsync(
            request,
            query => sortBy switch
            {
                "name" => Sort(query, x => x.Name),
                "code" => Sort(query, x => x.Code),
                "saleprice" => Sort(query, x => x.SalePrice),
                "rentalprice" => Sort(query, x => x.RentalPrice),
                "canbesold" => Sort(query, x => x.CanBeSold),
                "canberented" => Sort(query, x => x.CanBeRented),
                "rentalpricetype" => Sort(query, x => x.RentalPriceType),
                "updateddate" => Sort(query, x => x.UpdatedDate),

                null or "" or "createddate" =>
                    Sort(query, x => x.CreatedDate),

                _ => throw new ValidationException(ApiMessageKeys.InvalidFieldValue, ApiFieldKeys.SortBy)
            },
            x =>
                (!request.CanBeSold.HasValue ||
                    x.CanBeSold == request.CanBeSold.Value)
                &&
                (!request.CanBeRented.HasValue ||
                    x.CanBeRented == request.CanBeRented.Value)
                &&
                (!request.RentalPriceType.HasValue ||
                    x.RentalPriceType == request.RentalPriceType.Value)
                &&
                (string.IsNullOrEmpty(search) ||
                    x.Name.Contains(search) ||
                    x.Code.Contains(search) ||
                    (x.Description != null &&
                        x.Description.Contains(search))),
            cancellationToken);

        return await result.MapItemsAsync(MapAsync);
    }
}
