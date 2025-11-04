using ConsumeApi.DTOs.Country;
using ConsumeApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConsumeApi.Controllers.Admin
{
    [Route("admin/api/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
        }

        [HttpPost]
        public async Task<IActionResult> Create(CountryCreateDto request)
        {
            await _countryService.CreateAsync(request);
            return CreatedAtAction(nameof(Create), "Country Created successfullt");
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _countryService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> GetById([FromQuery] int id)
        {
            return Ok(await _countryService.GetByIdAsync(id));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            await _countryService.DeleteAsync(id);
            return Ok();
        }

        [HttpPut("({id})")]
        public async Task<IActionResult> Edit(int id, CountryEditDto request)
        {
            await _countryService.EditAsync(id, request);
            return Ok();
        }
    }
}
