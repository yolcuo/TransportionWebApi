using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.City;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitiesController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CitiesController(
            ICityService cityService)
        {
            _cityService = cityService;
        }

        [HasPermission(PermissionCodes.CityView)]
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] Guid? countryId = null)
        {
            var cities = await _cityService.GetAllAsync(countryId);

            return Ok(
                ApiResponse<List<CityDto>>.Ok(cities,
        ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CityView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var city = await _cityService.GetByIdAsync(id);

            if (city == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.City);

            return Ok(
                ApiResponse<CityDto>.Ok(city, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CityCreate)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCityDto request)
        {
            var city = await _cityService.AddAsync(request);

            var response = ApiResponse<CityDto>.Ok(
                city,
    ApiMessageKeys.RecordCreated);

            return CreatedAtAction(
                nameof(GetById),
                new { id = city.Id },
                response);
        }

        [HasPermission(PermissionCodes.CityUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCityDto request)
        {
            var city = await _cityService.UpdateAsync(
                id,
                request);

            if (city == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.City);

            return Ok(
                ApiResponse<CityDto>.Ok(
                    city, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.CityDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _cityService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.City);

            return Ok(
                ApiResponse<bool>.Ok(
                    true, ApiMessageKeys.RecordDeleted));
        }

        [HasPermission(PermissionCodes.CityView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] CityListRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _cityService.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<PagedResult<CityDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}