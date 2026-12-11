using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.API.Authorization;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Constants;
using TransportionWebApi.Core.Exceptions;
using TransportionWebApi.Core.Models.Pagination;
using TransportionWebApi.Core.Responses;
using TransportionWebApi.Entities.DTOs.Country;

namespace TransportionWebApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _countryService;

        public CountriesController(
            ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HasPermission(PermissionCodes.CountryView)]
        [HttpGet] 
        public async Task<IActionResult> GetAll()
        {
            var countries = await _countryService.GetAllAsync();

            return Ok(
                ApiResponse<List<CountryDto>>.Ok(countries, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CountryView)]
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var country = await _countryService.GetByIdAsync(id);

            if (country == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Country);

            return Ok(
                ApiResponse<CountryDto>.Ok(country, ApiMessageKeys.Success));
        }

        [HasPermission(PermissionCodes.CountryCreate)]
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCountryDto request)
        {
            var country = await _countryService.AddAsync(request);

            var response = ApiResponse<CountryDto>.Ok(
                country, ApiMessageKeys.RecordCreated);

            return CreatedAtAction(
                nameof(GetById),
                new { id = country.Id },
                response);
        }

        [HasPermission(PermissionCodes.CountryUpdate)]
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCountryDto request)
        {
            var country = await _countryService.UpdateAsync(
                id,
                request);

            if (country == null)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Country);

            return Ok(
                ApiResponse<CountryDto>.Ok(
                    country, ApiMessageKeys.RecordUpdated));
        }

        [HasPermission(PermissionCodes.CountryDelete)]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _countryService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException(ApiMessageKeys.EntityNotFound, ApiEntityKeys.Country);

            return Ok(
                ApiResponse<bool>.Ok(
                    true, ApiMessageKeys.RecordDeleted));
        }

        [HasPermission(PermissionCodes.CountryView)]
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
    [FromQuery] PaginationRequest request,
    CancellationToken cancellationToken)
        {
            var result = await _countryService.GetPagedAsync(
                request,
                cancellationToken);

            return Ok(
                ApiResponse<PagedResult<CountryDto>>.Ok(result, ApiMessageKeys.Success));
        }
    }
}