using ConsumeApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ConsumeApi.Controllers.Client
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _countryService;
        public CountryController(ICountryService countryService)
        {
            _countryService = countryService;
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
    }
}