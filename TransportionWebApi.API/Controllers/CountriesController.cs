using Microsoft.AspNetCore.Mvc;
using TransportionWebApi.BL.Interfaces;
using TransportionWebApi.Core.Exceptions;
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

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var countries = await _countryService.GetAllAsync();

            return Ok(
                ApiResponse<List<CountryDto>>.Ok(countries));
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var country = await _countryService.GetByIdAsync(id);

            if (country == null)
                throw new NotFoundException("Country not found.");

            return Ok(
                ApiResponse<CountryDto>.Ok(country));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateCountryDto request)
        {
            var country = await _countryService.AddAsync(request);

            var response = ApiResponse<CountryDto>.Ok(
                country,
                "Country created successfully.");

            return CreatedAtAction(
                nameof(GetById),
                new { id = country.Id },
                response);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] UpdateCountryDto request)
        {
            var country = await _countryService.UpdateAsync(
                id,
                request);

            if (country == null)
                throw new NotFoundException("Country not found.");

            return Ok(
                ApiResponse<CountryDto>.Ok(
                    country,
                    "Country updated successfully."));
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _countryService.DeleteAsync(id);

            if (!result)
                throw new NotFoundException("Country not found.");

            return Ok(
                ApiResponse<bool>.Ok(
                    true,
                    "Country deleted successfully."));
        }
    }
}